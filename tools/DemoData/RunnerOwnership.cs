using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using ConvenienceStore.Web.Data;
using ConvenienceStore.Web.Shared.Data;
using Npgsql;

namespace SmartMart.DemoData;

// A loopback address can be a tunnel. Require independent Docker control-plane
// facts and a marker on the actual database before the seed may mutate anything.
internal static class RunnerOwnership
{
    internal const string Protocol = "smartmart-demo-disposable-v1";

    internal static async Task RequireAsync(CuaHangDbContext db, NpgsqlConnectionStringBuilder connection)
    {
        var containerId = Environment.GetEnvironmentVariable("SMARTMART_DEMO_CONTAINER_ID") ?? "";
        var token = Environment.GetEnvironmentVariable("SMARTMART_DEMO_RUN_TOKEN") ?? "";
        Require(Regex.IsMatch(containerId, "^[0-9a-f]{64}$") && Regex.IsMatch(token, "^[0-9a-f]{64}$"),
            "missing or invalid runner-issued container ID/token");
        Require(connection.Host == "127.0.0.1", "seed must use the runner's exact IPv4 loopback binding");
        var tokenHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        using var inspect = JsonDocument.Parse(await Docker("inspect", "--type", "container", containerId));
        Require(inspect.RootElement.ValueKind == JsonValueKind.Array && inspect.RootElement.GetArrayLength() == 1,
            "container inspection did not identify exactly one owned instance");
        var container = inspect.RootElement[0];
        Require(container.GetProperty("Id").GetString() == containerId &&
                container.GetProperty("State").GetProperty("Running").GetBoolean(), "owned container is not running");
        var config = container.GetProperty("Config");
        var labels = config.GetProperty("Labels");
        Require(labels.GetProperty("smartmart.demo.protocol").GetString() == Protocol &&
                labels.GetProperty("smartmart.demo.token-sha256").GetString() == tokenHash,
            "container ownership label does not match the runner token");
        var dataDirectories = config.GetProperty("Env").EnumerateArray()
            .Select(value => value.GetString() ?? "")
            .Where(value => value.StartsWith("PGDATA=", StringComparison.Ordinal)).ToArray();
        Require(dataDirectories.Length == 1, "owned container has no unambiguous PGDATA");
        var dataDirectory = dataDirectories[0][7..];
        var host = container.GetProperty("HostConfig");
        Require(dataDirectory.StartsWith('/') && !dataDirectory.EndsWith('/') && Path.GetFullPath(dataDirectory) == dataDirectory &&
                host.TryGetProperty("Tmpfs", out var tmpfs) && tmpfs.ValueKind == JsonValueKind.Object &&
                tmpfs.TryGetProperty(dataDirectory, out _), "owned PGDATA is not disposable tmpfs storage");
        Require(IsNullOrEmpty(host, "Binds") && IsNullOrEmpty(host, "VolumesFrom"),
            "owned container must not reuse bind mounts or another container's volumes");
        foreach (var mount in container.GetProperty("Mounts").EnumerateArray())
        {
            var destination = mount.GetProperty("Destination").GetString() ?? "";
            var containsDatabaseFiles = destination == dataDirectory ||
                destination.StartsWith(dataDirectory.TrimEnd('/') + "/", StringComparison.Ordinal);
            Require(!containsDatabaseFiles || mount.GetProperty("Type").GetString() == "tmpfs",
                "PGDATA or its descendants have a persistent mount");
        }
        var bindings = container.GetProperty("NetworkSettings").GetProperty("Ports").GetProperty("5432/tcp");
        Require(bindings.ValueKind == JsonValueKind.Array && bindings.GetArrayLength() == 1 &&
                bindings[0].GetProperty("HostIp").GetString() == "127.0.0.1" &&
                bindings[0].GetProperty("HostPort").GetString() == connection.Port.ToString(CultureInfo.InvariantCulture),
            "database connection does not match the owned container's published loopback port");

        // Read the instance identity through Docker, independently of the caller's
        // TCP connection. A forwarded connection to another server cannot satisfy
        // this identity and the random per-run marker by merely using localhost.
        using var server = JsonDocument.Parse(await Docker("exec", containerId, "psql", "-X", "-At",
            "-v", "ON_ERROR_STOP=1", "-U", "postgres", "-d", "postgres", "-c", """
            SELECT json_build_object(
              'system_identifier',system_identifier::text,
              'postmaster_started_at',pg_catalog.pg_postmaster_start_time(),
              'data_directory',current_setting('data_directory'),
              'version_num',current_setting('server_version_num'))
            FROM pg_catalog.pg_control_system()
            """));
        var facts = server.RootElement;
        var systemIdentifier = facts.GetProperty("system_identifier").GetString()!;
        var postmasterStarted = DateTimeOffset.Parse(facts.GetProperty("postmaster_started_at").GetString()!,
            CultureInfo.InvariantCulture).ToUniversalTime();
        var version = int.Parse(facts.GetProperty("version_num").GetString()!, CultureInfo.InvariantCulture);
        Require(version is >= 170000 and < 180000 &&
                facts.GetProperty("data_directory").GetString() == dataDirectory,
            "owned server version or data directory differs from the inspected container");
        Require(await db.DocMotGiaTriAsync(
            "SELECT to_regclass('smartmart_demo_guard.runner_ownership') IS NOT NULL", default) is true,
            "database has no runner-issued ownership marker");
        var matched = await db.DocMotGiaTriAsync("""
            SELECT COUNT(*)=1 AND COALESCE(bool_and(
              m.protocol=@protocol AND m.token_sha256=@token_hash AND m.container_id=@container_id
              AND m.system_identifier=@system_id AND m.system_identifier=c.system_identifier::text
              AND m.postmaster_started_at=@started AND m.postmaster_started_at=pg_catalog.pg_postmaster_start_time()
              AND m.database_name=current_database() AND m.database_oid=d.oid
              AND m.data_directory=@data_directory AND m.data_directory=current_setting('data_directory')
              AND m.created_by=session_user AND session_user=current_user),FALSE)
            FROM smartmart_demo_guard.runner_ownership m
            CROSS JOIN pg_catalog.pg_control_system() c
            JOIN pg_catalog.pg_database d ON d.datname=current_database()
            """, default, ("@protocol", Protocol), ("@token_hash", tokenHash), ("@container_id", containerId),
            ("@system_id", systemIdentifier), ("@started", postmasterStarted), ("@data_directory", dataDirectory));
        Require(matched is true, "runner marker does not match this token, container, server or database identity");
        Console.WriteLine("Runner/container/server/database ownership verified before seed mutation.");
    }

    private static bool IsNullOrEmpty(JsonElement parent, string name) =>
        !parent.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null ||
        value.ValueKind == JsonValueKind.Array && value.GetArrayLength() == 0;

    private static void Require(bool condition, string reason)
    {
        if (!condition) throw new InvalidOperationException($"Seed ownership refused: {reason}.");
    }

    private static async Task<string> Docker(params string[] arguments)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo("docker")
            {
                RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false
            }
        };
        foreach (var argument in arguments) process.StartInfo.ArgumentList.Add(argument);
        Require(process.Start(), "Docker inspection could not start");
        var output = process.StandardOutput.ReadToEndAsync(timeout.Token);
        var error = process.StandardError.ReadToEndAsync(timeout.Token);
        try
        {
            await Task.WhenAll(process.WaitForExitAsync(timeout.Token), output, error);
        }
        catch (OperationCanceledException)
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
            throw new InvalidOperationException("Seed ownership refused: Docker inspection timed out.");
        }
        // Never echo Docker inspect output: it contains the synthetic DB password.
        Require(process.ExitCode == 0, "Docker could not verify the owned container/server");
        return await output;
    }
}
