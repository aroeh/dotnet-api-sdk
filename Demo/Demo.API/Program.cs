using Demo.API.Core.Extensions;
using Demo.API.Infrastructure.MongoDb.Documents;
using Demo.API.Infrastructure.MongoDb.Extensions;
using Dotnet.API.MongoDb.SDK.Extensions;
using Dotnet.API.MongoDb.SDK.Health;
using Dotnet.API.OpenTelemetry.SDK.Extensions;
using Dotnet.API.Redis.SDK.Extensions;
using Dotnet.API.SDK.Extensions;
using Dotnet.API.SDK.Health;
using Dotnet.Azure.SDK.Extensions;
using Microsoft.AspNetCore.Http.Json;
using System.Reflection;
using System.Text.Json.Serialization;

namespace Demo.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

        // Setup a startup background service and register the health check to help demo the ready and live health check endpoints.
        builder.Services.AddHostedService<StartupBackgroundService>();
        builder.Services.AddSingleton<StartupHealthCheck>();

        var assembly = Assembly.GetExecutingAssembly();

        // Read app settings, env variables, and user secrets
        builder.Configuration.AddConfigSettings(assembly);

        // get additional app settings from Azure App Configuration
        builder.Configuration.AddAzureAppConfigSettings([builder.Environment.EnvironmentName]);
        builder.Configuration.AddAzureAppConfigFeatureFlags(builder.Services, [builder.Environment.EnvironmentName]);

        // Add services to the container.
        builder.AddAppOpenTelemetry(assembly);

        // Add API versioning to the controllers.  By default it is configured for query string versioning
        // and requires the query string param api-version on calls to the API.
        builder.Services.AddVersioning();

        builder.Services.AddControllers()
            .AddJsonOptions(options => // handle enum json serialization for incoming requests
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        // handle enum json serialization for responses
        builder.Services.Configure<JsonOptions>(options =>
        {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        // register default exception handler from the SDK
        builder.Services.AddExceptionHandlerAndProblemDetails();

        // use the sdk to register all specified types of health checks
        builder.Services.AddHealth<StartupHealthCheck>();
        builder.Services.AddHealth<MongoDbHealthCheck>("MongoDb", null, ["db"]);

        // register dependencies for core and infrastructure repos
        builder.Services.AddCoreOrchestrations();
        builder.Services.AddInfrastructureRepos();
        builder.Services.AddRedisScopedServices(builder.Configuration);

        // add SDK dependencies
        builder.Services.ConfigureMongoDbOptions(builder.Configuration);
        builder.Services.AddScopedMongoDbRepo<RestuarantDocument>("restuarants");

        var app = builder.Build();
        app.Logger.LogInformation("Building application...Complete");

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        // add this register the app to dynamically refresh configuration values
        app.UseAzureAppConfiguration();

        // use the exception handler
        app.UseExceptionHandler();

        app.UseHttpsRedirection();

        // map the health check endpoint and setup a custom writer
        app.UseHealthChecks(builder.Configuration);

        app.UseAuthorization();

        app.MapControllers();

        app.Logger.LogInformation("Running application");
        app.Run();
    }
}
