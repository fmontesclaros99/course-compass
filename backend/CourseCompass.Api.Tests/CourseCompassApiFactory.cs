using System.Data.Common;
using CourseCompass.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CourseCompass.Api.Tests;

/// <summary>
/// Starts the API against its own in-memory SQLite database. The app applies the migrations and seed data
/// on startup, so every test class that uses this factory starts from the same data.
/// </summary>
public sealed class CourseCompassApiFactory : WebApplicationFactory<Program>
{
    // An in-memory SQLite database lives as long as its connection, so the factory keeps one open.
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    /// <summary>Counts the SQL commands the API sends, so tests can check how many round-trips a request makes.</summary>
    public SqlCommandCounter SqlCommands { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<CourseCompassDbContext>>();
            services.AddDbContext<CourseCompassDbContext>(options =>
                options.UseSqlite(_connection).AddInterceptors(SqlCommands));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
    }
}

public sealed class SqlCommandCounter : DbCommandInterceptor
{
    private readonly List<string> _commands = [];

    public IReadOnlyList<string> Commands
    {
        get { lock (_commands) { return [.. _commands]; } }
    }

    public void Reset()
    {
        lock (_commands) { _commands.Clear(); }
    }

    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command, CommandExecutedEventData eventData, DbDataReader result, CancellationToken cancellationToken = default)
    {
        lock (_commands) { _commands.Add(command.CommandText); }
        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }
}