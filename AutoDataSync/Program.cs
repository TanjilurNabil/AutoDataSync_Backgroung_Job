using AutoDataSync.Data;
using AutoDataSync.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration(config =>
    {
        config.AddJsonFile("appsettings.json", optional: false);
    })
    .ConfigureServices((context, services) =>
    {
        services.AddDbContext<SqlServerDbContext>(options =>
        {
            options.UseSqlServer(context.Configuration.GetConnectionString("SqlServer"));
        });
        services.AddDbContext<SqliteDbContext>(options =>
        {
            options.UseSqlite(context.Configuration.GetConnectionString("Sqlite"));
        });
        services.AddScoped<DataSyncService>();
        services.AddHostedService<SyncBackgroundService>();
    })
    .Build();

using (var scope = host.Services.CreateScope())
{
    var sqlite = scope.ServiceProvider.GetRequiredService<SqliteDbContext>();
    await sqlite.Database.MigrateAsync();
}

await host.RunAsync();