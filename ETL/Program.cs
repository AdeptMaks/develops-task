using System.Reflection;
using ETL.Configurations;
using ETL.Data;
using ETL.Data.Repositories;
using ETL.Domain.Interfaces.Repositories;
using ETL.Domain.Interfaces.Services;
using ETL.HostedServices;
using ETL.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((hostContext, services) =>
{
    var configuration = hostContext.Configuration;
    var connectionString = configuration.GetConnectionString("MsSqlServer")!;
    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString, sqlServerOptions =>
        {
            sqlServerOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null
            );
        })
    );
    var redisConnectionString = configuration.GetConnectionString("Redis")!;
    services.AddSingleton<IConnectionMultiplexer>(sp =>
        ConnectionMultiplexer.Connect(redisConnectionString!)
    );
    services.AddScoped<ITripRepository, TripRepository>();
    services.AddScoped<IUrlService, UrlService>();
    services.AddScoped<IDuplicateFileService ,DuplicateFileService>();
    services.AddScoped<IDataValidator, DataValidator>();
    services.AddHostedService<ConsoleHostedListener>();
    services.AddMapping();
    services.AddHttpClient();

    services.AddLogging();

});

using var host = builder.Build();
var logger = host.Services.GetRequiredService<ILogger<Program>>();

host.MigrateDatabase();
logger.LogInformation("ETL Database migrated successfully.");

await host.RunAsync();
