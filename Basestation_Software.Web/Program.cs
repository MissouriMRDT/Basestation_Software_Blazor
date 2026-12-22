using Basestation_Software.Web.Core;
using Basestation_Software.Web.Core.Services;
using Basestation_Software.Web.Models;
using Blazored.Toast;
using Microsoft.EntityFrameworkCore;
using RoveComm;

#pragma warning disable IDE0211 // Convert to 'Program.Main' style program

Directory.CreateDirectory("Data");

using (var context = new DatabaseContext())
{
    DatabaseInitializer.InitializeDatabase(context);
}

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddServerSideBlazor()
        .AddCircuitOptions(option =>
        {
            option.DetailedErrors = true;
            option.DisconnectedCircuitRetentionPeriod = TimeSpan.FromSeconds(10);
        })
        .AddHubOptions(option => option.MaximumReceiveMessageSize = 10_000_000); // Configures the message size for SignalR connections.
builder.Services.AddScoped<CookieService>();
builder.Services.AddSingleton<VRService>();
builder.Services.AddSingleton<CameraService>();
builder.Services.AddSingleton<Rover3DService>();
builder.Services.AddSingleton<GPSWaypointState>();
builder.Services.AddSingleton<PingService>();
builder.Services.AddSingleton<OpService>();
builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddDbContextFactory<DatabaseContext>();
builder.Services.AddRoveComm();
builder.Services.AddBlazoredToast();
builder.Services.AddSingleton<SwitchMonitorService>();
builder.Services.AddHostedService((sp) => sp.GetRequiredService<SwitchMonitorService>());

var app = builder.Build();

app.MapStaticAssets();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode();

app.MapGet("/MapTiles/{z}/{y}/{x}.png", TileController.GetMapTileImage);
app.MapGet("/LidarTiles/{z}/{y}/{x}.png", TileController.GetLidarTileImage);

app.Run();

public static class DatabaseInitializer
{
    public static void InitializeDatabase(DatabaseContext context)
    {
        bool databaseExisted = File.Exists("Data/data.db");

        context.Database.OpenConnection();
        using (var command = context.Database.GetDbConnection().CreateCommand())
        {
            command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = '__EFMigrationsHistory'";
            long migrationHistoryTableCount = Convert.ToInt64(command.ExecuteScalar());

            long initialMigrationCount = 0;
            if (migrationHistoryTableCount > 0)
            {
                command.CommandText = "SELECT COUNT(*) FROM \"__EFMigrationsHistory\" WHERE \"MigrationId\" = '20261217145647_InitialSchema';";
                initialMigrationCount = Convert.ToInt64(command.ExecuteScalar());
            }

            if (databaseExisted && (migrationHistoryTableCount == 0 || initialMigrationCount == 0))
            {
                command.CommandText = "CREATE TABLE IF NOT EXISTS \"__EFMigrationsHistory\" (\"MigrationId\" TEXT NOT NULL CONSTRAINT \"PK___EFMigrationsHistory\" PRIMARY KEY, \"ProductVersion\" TEXT NOT NULL);";
                command.ExecuteNonQuery();

                string createScript = context.Database.GenerateCreateScript();
                foreach (System.Text.RegularExpressions.Match match in
                    System.Text.RegularExpressions.Regex.Matches(createScript, @"CREATE TABLE\b.*?;", System.Text.RegularExpressions.RegexOptions.Singleline))
                {
                    command.CommandText = match.Value.Replace("CREATE TABLE", "CREATE TABLE IF NOT EXISTS", StringComparison.Ordinal);
                    command.ExecuteNonQuery();
                }

                command.CommandText = "INSERT OR IGNORE INTO \"__EFMigrationsHistory\" (\"MigrationId\", \"ProductVersion\") VALUES ('20261217145647_InitialSchema', '10.0.2');";
                command.ExecuteNonQuery();
            }
        }
        context.Database.CloseConnection();

        context.Database.Migrate();
    }
}
