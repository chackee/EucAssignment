using EUC.Assignment.Server.Services;
using EUC.Assignment.Server.Storage;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace EUC.Assignment.Server.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddDatabase(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));
        }

        services.AddDbContext<EucDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });
    }

    public static void RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<IContactFormService, ContactFormService>();
        services.AddScoped<IContactFormRepository, ContactFormRepository>();
    }

    public static void AddSerilog(this IServiceCollection services)
    {


        /*var currentDateTime = DateTime.Now;
        var logDirectory = Path.Combine(AppContext.BaseDirectory, "Logs");
        Directory.CreateDirectory(logDirectory);
        var logFilePath = Path.Combine(logDirectory, $"log-{currentDateTime:yyyyMMdd_HHmmss}.log");

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .WriteTo.File(logFilePath, rollingInterval: RollingInterval.Day)
            .CreateLogger();

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(Log.Logger, dispose: true);
            builder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddSingleton(Log.Logger);*/
    }
}
