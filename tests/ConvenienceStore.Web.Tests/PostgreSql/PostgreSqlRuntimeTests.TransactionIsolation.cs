using Npgsql;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// #293: database-level atomicity checks on the fixture-owned PostgreSQL 17
// database. These tests do NOT claim effective production ACL/RLS validation
// for the smartmart_backend login.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Pg17_ExplicitRollbackDoesNotLeaveInsertedCategory()
    {
        const string category = "qa293_rollback_category";
        await using (var writer = new NpgsqlConnection(_connection))
        {
            await writer.OpenAsync();
            await using var transaction = await writer.BeginTransactionAsync();
            await using (var insert = new NpgsqlCommand(
                "INSERT INTO smartmart.danh_muc(ten) VALUES (@name)", writer, transaction))
            {
                insert.Parameters.AddWithValue("name", category);
                Assert.Equal(1, await insert.ExecuteNonQueryAsync());
            }

            // A second connection must not see an uncommitted write.
            await using (var observer = new NpgsqlConnection(_connection))
            {
                await observer.OpenAsync();
                await using var check = new NpgsqlCommand(
                    "SELECT count(*) FROM smartmart.danh_muc WHERE ten = @name", observer);
                check.Parameters.AddWithValue("name", category);
                Assert.Equal(0L, (long)(await check.ExecuteScalarAsync())!);
            }

            await transaction.RollbackAsync();
        }

        await using var verify = new NpgsqlConnection(_connection);
        await verify.OpenAsync();
        await using var command = new NpgsqlCommand(
            "SELECT count(*) FROM smartmart.danh_muc WHERE ten = @name", verify);
        command.Parameters.AddWithValue("name", category);
        Assert.Equal(0L, (long)(await command.ExecuteScalarAsync())!);
    }

    [Fact]
    public async Task Pg17_ExplicitCommitMakesInsertedCategoryVisible()
    {
        const string category = "qa293_commit_category";
        await using (var writer = new NpgsqlConnection(_connection))
        {
            await writer.OpenAsync();
            await using var transaction = await writer.BeginTransactionAsync();
            await using (var insert = new NpgsqlCommand(
                "INSERT INTO smartmart.danh_muc(ten) VALUES (@name)", writer, transaction))
            {
                insert.Parameters.AddWithValue("name", category);
                Assert.Equal(1, await insert.ExecuteNonQueryAsync());
            }
            await transaction.CommitAsync();
        }

        await using var observer = new NpgsqlConnection(_connection);
        await observer.OpenAsync();
        await using var check = new NpgsqlCommand(
            "SELECT count(*) FROM smartmart.danh_muc WHERE ten = @name", observer);
        check.Parameters.AddWithValue("name", category);
        Assert.Equal(1L, (long)(await check.ExecuteScalarAsync())!);
    }
    [Fact]
    public async Task Pg17_SqlErrorAbortsTransactionAndLeavesNoPartialCategory()
    {
        const string category = "qa293_error_atomicity";
        await using (var writer = new NpgsqlConnection(_connection))
        {
            await writer.OpenAsync();
            await using var transaction = await writer.BeginTransactionAsync();
            await using (var insert = new NpgsqlCommand(
                "INSERT INTO smartmart.danh_muc(ten) VALUES (@name)", writer, transaction))
            {
                insert.Parameters.AddWithValue("name", category);
                Assert.Equal(1, await insert.ExecuteNonQueryAsync());
            }

            // A SQL error invalidates the transaction; none of its earlier
            // successful statements may be committed as a partial write.
            await using (var fail = new NpgsqlCommand("SELECT 1 / 0", writer, transaction))
            {
                var error = await Assert.ThrowsAsync<PostgresException>(
                    async () => await fail.ExecuteScalarAsync());
                Assert.Equal(PostgresErrorCodes.DivisionByZero, error.SqlState);
            }

            await using (var rejected = new NpgsqlCommand("SELECT 1", writer, transaction))
            {
                var error = await Assert.ThrowsAsync<PostgresException>(
                    async () => await rejected.ExecuteScalarAsync());
                Assert.Equal(PostgresErrorCodes.InFailedSqlTransaction, error.SqlState);
            }
            await transaction.RollbackAsync();
        }

        await using var observer = new NpgsqlConnection(_connection);
        await observer.OpenAsync();
        await using var check = new NpgsqlCommand(
            "SELECT count(*) FROM smartmart.danh_muc WHERE ten = @name", observer);
        check.Parameters.AddWithValue("name", category);
        Assert.Equal(0L, (long)(await check.ExecuteScalarAsync())!);
    }

}
