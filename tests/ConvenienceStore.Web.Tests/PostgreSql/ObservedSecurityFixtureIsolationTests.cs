using System.Security.Cryptography;
using System.Text;
using Npgsql;
using Xunit.Abstractions;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// Every case owns a whole fresh fixture lifetime. This collection and the
// BackendRoleContract collection are both non-parallel: the role is cluster-wide.
[CollectionDefinition("BackendRoleFixtureIsolation", DisableParallelization = true)]
public sealed class BackendRoleFixtureIsolationCollection { }

[Collection("BackendRoleFixtureIsolation")]
[Trait("Database", "PostgreSql")]
public sealed class ObservedSecurityFixtureIsolationTests(ITestOutputHelper output) : IAsyncLifetime
{
    private readonly List<SmokeRolePostgreSqlFixture> _fixtures = [];

    public async Task InitializeAsync()
    {
        await SmokeRolePostgreSqlFixture.AssertDedicatedClusterCleanAsync();
        output.WriteLine("Before case: dedicated PG17 cluster has 0 non-default databases and 0 smartmart_backend roles.");
    }

    public async Task DisposeAsync()
    {
        var errors = new List<Exception>();
        foreach (var fixture in _fixtures.AsEnumerable().Reverse())
        {
            try { await fixture.DisposeAsync(); }
            catch (Exception error) { errors.Add(error); }
        }
        try
        {
            await SmokeRolePostgreSqlFixture.AssertDedicatedClusterCleanAsync();
            output.WriteLine("After case: dedicated PG17 cluster has 0 non-default databases and 0 smartmart_backend roles.");
        }
        catch (Exception error) { errors.Add(error); }
        if (errors.Count != 0) throw new AggregateException("Isolation test lifetime cleanup failed.", errors);
    }

    private SmokeRolePostgreSqlFixture NewFixture()
    {
        var fixture = new SmokeRolePostgreSqlFixture();
        _fixtures.Add(fixture);
        return fixture;
    }

    private async Task<(SmokeRolePostgreSqlFixture Fixture, string Baseline)> InitializeFixtureAsync()
    {
        var fixture = NewFixture();
        await fixture.InitializeAsync();
        var baseline = await fixture.ReadBaselineAclFingerprintAsync();
        await AssertIsolationAsync(fixture, baseline, "Initialized fixture");
        return (fixture, baseline);
    }

    private async Task AssertIsolationAsync(SmokeRolePostgreSqlFixture fixture, string baseline, string phase)
    {
        await fixture.AssertSafeRoleAsync();
        Assert.Equal(baseline, await fixture.ReadBaselineAclFingerprintAsync());
        await fixture.AssertNoObservedDatabaseAsync();
        Assert.Equal(0, fixture.PendingFailureCount);
        var digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(baseline))).ToLowerInvariant();
        output.WriteLine($"{phase}: real LOGIN current_user=session_user=smartmart_backend; row_security=on; " +
            $"unsafe attributes/memberships/settings=0; baseline ACL/RLS SHA256={digest}; observed databases=0.");
    }

    private void AssertOnlyInjectedFailures(AggregateException error, params RoleFixtureFaultPoint[] expected)
    {
        var failures = error.Flatten().InnerExceptions;
        Assert.Equal(expected.Length, failures.Count);
        var actual = failures.Select(failure => Assert.IsType<RoleFixtureInjectedException>(failure).Point);
        Assert.Equal(expected.OrderBy(point => point).ToArray(), actual.OrderBy(point => point).ToArray());
        output.WriteLine("Expected failures reported, including recovered attempts: " + string.Join(", ", expected));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExplicitClassOrder_SameFixture_PreservesRoleBaselineAndCleanup(bool reverse)
    {
        var (fixture, baseline) = await InitializeFixtureAsync();
        var acl = new ObservedAclPostgreSqlTests(fixture);
        var behavior = new ObservedSecurityBehaviorPostgreSqlTests(fixture);

        // Invoke the complete original suites explicitly. This proves both class
        // orders within one fixture; it does not assume an xUnit scheduling order.
        var suites = new (string Name, Func<Task> Run)[]
        {
            ("ACL/RLS-A: ObservedAclPostgreSqlTests", async () =>
            {
                await acl.RealBackendLogin_ObservedAclAndRls_DenyForbiddenWritesAndRollbackAllowedWrite();
                await acl.RealBackendLogin_ObservedCatalog_MatchesExactLocalSecurityContract();
            }),
            ("ACL/RLS-B: ObservedSecurityBehaviorPostgreSqlTests", async () =>
            {
                await behavior.RealBackend_ObservedRls_VisibilityAndWithCheck_AreDistinctFromAcl();
                await behavior.RealBackend_SequenceAndFunctionPermissions_AndUpdatedAtTrigger();
                await behavior.RealBackend_ExactTriggerInventory_MatchesBaselineAttachments();
                await behavior.RealBackend_HistoryAclAndAppendOnlyTriggers_RejectMutationIndependently();
                await behavior.RealBackend_InvoiceGuard_ProtectsFinancialSnapshotAndRollback();
            })
        };
        if (reverse) Array.Reverse(suites);
        output.WriteLine("Explicit same-fixture execution order: " + string.Join(" -> ", suites.Select(suite => suite.Name)));
        foreach (var suite in suites)
        {
            output.WriteLine("Starting " + suite.Name);
            await suite.Run();
            await AssertIsolationAsync(fixture, baseline, "After " + suite.Name);
        }
        Assert.Equal(0, fixture.InjectedFailureCount);
    }

    [Theory]
    [InlineData("AfterRoleCreated")]
    [InlineData("AfterBaselineDatabaseCreated")]
    [InlineData("AfterBaselinePrepared")]
    public async Task InitializationFailure_RemovesEveryPartiallyCreatedResource(string stage)
    {
        var point = Enum.Parse<RoleFixtureFaultPoint>(stage);
        var fixture = NewFixture();
        fixture.FailAt(point);
        var error = await Assert.ThrowsAsync<RoleFixtureInjectedException>(() => fixture.InitializeAsync());
        Assert.Equal(point, error.Point);
        Assert.Equal(1, fixture.InjectedFailureCount);
        Assert.Equal(0, fixture.PendingFailureCount);
        await SmokeRolePostgreSqlFixture.AssertDedicatedClusterCleanAsync();
        output.WriteLine($"{stage}: preparation failed as injected; runtime role and all owned databases are absent.");
        // Disposal after failed initialization is safe and idempotent.
        await fixture.DisposeAsync();
        await SmokeRolePostgreSqlFixture.AssertDedicatedClusterCleanAsync();
    }

    [Theory]
    [InlineData("AfterObservedDatabaseCreated")]
    [InlineData("AfterObservedAclApplied")]
    public async Task ObservedPreparationFailure_PreservesBaselineAndSafeLogin_AndCanRetry(string stage)
    {
        var (fixture, baseline) = await InitializeFixtureAsync();
        var point = Enum.Parse<RoleFixtureFaultPoint>(stage);
        fixture.FailAt(point);
        var error = await Assert.ThrowsAsync<RoleFixtureInjectedException>(() => fixture.PrepareObservedDatabaseAsync());
        Assert.Equal(point, error.Point);
        Assert.Equal(1, fixture.InjectedFailureCount);
        await AssertIsolationAsync(fixture, baseline, "After preparation failure at " + stage);

        await new ObservedAclPostgreSqlTests(fixture).RealBackendLogin_ObservedCatalog_MatchesExactLocalSecurityContract();
        await AssertIsolationAsync(fixture, baseline, "After successful preparation retry");
    }

    [Fact]
    public async Task InitializationAndCleanupFailure_PreservesBothErrors_AndLeavesNoResources()
    {
        var fixture = NewFixture();
        fixture.FailAt(RoleFixtureFaultPoint.AfterBaselineDatabaseCreated);
        fixture.FailAt(RoleFixtureFaultPoint.BeforeBaselineDatabaseDrop);
        var error = await Assert.ThrowsAsync<AggregateException>(() => fixture.InitializeAsync());
        AssertOnlyInjectedFailures(error, RoleFixtureFaultPoint.AfterBaselineDatabaseCreated,
            RoleFixtureFaultPoint.BeforeBaselineDatabaseDrop);
        Assert.Equal(2, fixture.InjectedFailureCount);
        Assert.Equal(0, fixture.PendingFailureCount);
        await SmokeRolePostgreSqlFixture.AssertDedicatedClusterCleanAsync();
        output.WriteLine("Combined initialization/cleanup failure: bounded retry removed database and runtime role; both errors retained.");
    }

    [Fact]
    public async Task ObservedPreparationAndCleanupFailure_PreservesBothErrors_AndRestoresIsolation()
    {
        var (fixture, baseline) = await InitializeFixtureAsync();
        fixture.FailAt(RoleFixtureFaultPoint.AfterObservedAclApplied);
        fixture.FailAt(RoleFixtureFaultPoint.BeforeObservedDatabaseDrop);
        var error = await Assert.ThrowsAsync<AggregateException>(() => fixture.PrepareObservedDatabaseAsync());
        AssertOnlyInjectedFailures(error, RoleFixtureFaultPoint.AfterObservedAclApplied,
            RoleFixtureFaultPoint.BeforeObservedDatabaseDrop);
        Assert.Equal(2, fixture.InjectedFailureCount);
        await AssertIsolationAsync(fixture, baseline, "After combined observed preparation/cleanup failure");

        await new ObservedAclPostgreSqlTests(fixture).RealBackendLogin_ObservedCatalog_MatchesExactLocalSecurityContract();
        await AssertIsolationAsync(fixture, baseline, "After successful combined-failure retry");
    }

    [Fact]
    public async Task RepeatedCleanupFailure_IsReportedWithResidue_ThenExplicitRetryRemovesIt()
    {
        var (fixture, baseline) = await InitializeFixtureAsync();
        await fixture.PrepareObservedDatabaseAsync();
        fixture.FailAt(RoleFixtureFaultPoint.BeforeObservedDatabaseDrop, occurrences: 2);
        var error = await Assert.ThrowsAsync<AggregateException>(() => fixture.DropObservedDatabaseAsync());
        var failures = error.Flatten().InnerExceptions;
        var injected = failures.OfType<RoleFixtureInjectedException>().ToArray();
        Assert.Equal(2, injected.Length);
        Assert.All(injected, failure => Assert.Equal(RoleFixtureFaultPoint.BeforeObservedDatabaseDrop, failure.Point));
        var residueFailure = Assert.Single(failures.Where(failure => failure is not RoleFixtureInjectedException));
        Assert.Contains("Owned observed database remains after cleanup.", residueFailure.Message);
        Assert.Equal(2, fixture.InjectedFailureCount);
        Assert.Equal(0, fixture.PendingFailureCount);
        Assert.True(await fixture.ObservedDatabaseExistsAsync());
        await fixture.AssertSafeRoleAsync();
        Assert.Equal(baseline, await fixture.ReadBaselineAclFingerprintAsync());
        // A failed cleanup must not permit a second profile to silently reuse it.
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.PrepareObservedDatabaseAsync());
        output.WriteLine("Both cleanup attempts failed: retained owned database was explicitly reported; safe LOGIN and baseline unchanged.");

        await fixture.DropObservedDatabaseAsync();
        await AssertIsolationAsync(fixture, baseline, "After explicit cleanup retry");
        await new ObservedAclPostgreSqlTests(fixture).RealBackendLogin_ObservedCatalog_MatchesExactLocalSecurityContract();
        await AssertIsolationAsync(fixture, baseline, "After reuse following explicit cleanup retry");
    }

    [Theory]
    [InlineData("BeforeObservedDatabaseDrop")]
    [InlineData("BeforeBaselineDatabaseDrop")]
    [InlineData("BeforeRoleDrop")]
    public async Task LifetimeCleanupFailure_AttemptsAllResources_AndLeavesFreshCluster(string stage)
    {
        var (fixture, baseline) = await InitializeFixtureAsync();
        await fixture.PrepareObservedDatabaseAsync();
        Assert.Equal(baseline, await fixture.ReadBaselineAclFingerprintAsync());
        var point = Enum.Parse<RoleFixtureFaultPoint>(stage);
        fixture.FailAt(point);
        var error = await Assert.ThrowsAsync<AggregateException>(() => fixture.DisposeAsync());
        AssertOnlyInjectedFailures(error, point);
        Assert.Equal(1, fixture.InjectedFailureCount);
        Assert.Equal(0, fixture.PendingFailureCount);
        await SmokeRolePostgreSqlFixture.AssertDedicatedClusterCleanAsync();
        output.WriteLine($"{stage}: cleanup error surfaced after bounded recovery; baseline/observed databases and runtime role are absent.");

        // A completely new lifetime can authenticate the real backend role again.
        var (next, nextBaseline) = await InitializeFixtureAsync();
        await new ObservedAclPostgreSqlTests(next).RealBackendLogin_ObservedCatalog_MatchesExactLocalSecurityContract();
        await AssertIsolationAsync(next, nextBaseline, "New lifetime after cleanup error");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BusinessFailure_RestoresUnsafeRoleAndDiscardsTemporaryAclRls(bool failCleanup)
    {
        var (fixture, baseline) = await InitializeFixtureAsync();
        var expected = new InvalidOperationException("Injected exception after disposable security mutations.");
        if (failCleanup) fixture.FailAt(RoleFixtureFaultPoint.BeforeObservedDatabaseDrop);

        async Task Run() => await fixture.InObservedDatabaseAsync(async () =>
        {
            // Business data is created using the real LOGIN before any unsafe role
            // attribute is injected. Admin SQL below is only a disposable test control.
            await using (var backend = new NpgsqlConnection(fixture.ObservedBackendConnection))
            {
                await backend.OpenAsync();
                await using var command = new NpgsqlCommand("""
                    INSERT INTO smartmart.danh_muc(id,ten) VALUES (9901,'QA interrupted observed probe')
                    """, backend);
                Assert.Equal(1, await command.ExecuteNonQueryAsync());
            }
            var settings = new NpgsqlConnectionStringBuilder(fixture.AdminConnection)
            {
                Database = new NpgsqlConnectionStringBuilder(fixture.ObservedBackendConnection).Database
            };
            Assert.NotEqual(new NpgsqlConnectionStringBuilder(fixture.AdminConnection).Database, settings.Database);
            await using (var admin = new NpgsqlConnection(settings.ConnectionString))
            {
                await admin.OpenAsync();
                await using var command = new NpgsqlCommand("""
                    CREATE POLICY qa_interrupted_restrictive ON smartmart.danh_muc
                        AS RESTRICTIVE FOR ALL TO smartmart_backend USING (false) WITH CHECK (false);
                    GRANT UPDATE, DELETE ON smartmart.ct_hoa_don TO smartmart_backend;
                    """, admin);
                await command.ExecuteNonQueryAsync();
            }
            await fixture.SetRoleStateAsync("bypass");
            await fixture.SetRoleStateAsync("row-security");
            throw expected;
        });

        if (failCleanup)
        {
            var error = await Assert.ThrowsAsync<AggregateException>(Run);
            var failures = error.Flatten().InnerExceptions;
            Assert.Equal(2, failures.Count);
            Assert.Contains(expected, failures);
            var injected = Assert.Single(failures.OfType<RoleFixtureInjectedException>());
            Assert.Equal(RoleFixtureFaultPoint.BeforeObservedDatabaseDrop, injected.Point);
            Assert.Equal(1, fixture.InjectedFailureCount);
        }
        else
        {
            Assert.Same(expected, await Assert.ThrowsAsync<InvalidOperationException>(Run));
            Assert.Equal(0, fixture.InjectedFailureCount);
        }
        await AssertIsolationAsync(fixture, baseline, "After interrupted business probe; cleanup fault=" + failCleanup);
        await new ObservedAclPostgreSqlTests(fixture).RealBackendLogin_ObservedCatalog_MatchesExactLocalSecurityContract();
        await AssertIsolationAsync(fixture, baseline, "Next profile has exact AS-IS ACL/RLS after interrupted probe");
    }
}
