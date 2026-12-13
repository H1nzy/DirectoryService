using DirectoryService.Application;
using DirectoryService.Infrastructure;
using DirectoryService.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using Shared;

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .AddEnvironmentVariables()
        .Build())
    .CreateLogger();

try
{
    Log.Information("Starting DirectoryService.Web");

    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
    builder.Services.AddDbContext<AppDbContext>(options =>
        options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention());

    builder.Services.AddOpenApi(options =>
    {
        options.CreateSchemaReferenceId = type =>
        {
            if (type.Type == typeof(Errorr))
            {
                return "Error";
            }

            return OpenApiOptions.CreateDefaultSchemaReferenceId(type);
        };
    });

    builder.Services.AddControllers()
        .ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .SelectMany(e => e.Value!.Errors.Select(err =>
                        Errorr.Validation(
                            code: "value.is.invalid",
                            message: string.IsNullOrWhiteSpace(err.ErrorMessage)
                                ? "Invalid input value"
                                : err.ErrorMessage,
                            invalidField: e.Key)))
                    .ToList();

                var errorCollection = new Errors(errors);
                var envelope = Envelope.Error(errorCollection);

                return new BadRequestObjectResult(envelope);
            };
        });

    builder.Services.AddCore(builder.Configuration);

    builder.Services.AddScoped<CreateLocationUseCase>();
    builder.Services.AddScoped<UpdateLocationUseCase>();
    builder.Services.AddScoped<CreateDepartmentUseCase>();
    builder.Services.AddScoped<UpdateDepartmentUseCase>();
    builder.Services.AddScoped<IDepartmentLocationRepository, EFDepartmentLocationRepository>();
    builder.Services.AddScoped<LinkLocationUseCase>();
    builder.Services.AddScoped<UnLinkLocationUseCase>();

    string repositoryType = "EF";
    if (repositoryType == "EF")
    {
        builder.Services.AddScoped<ILocationRepository, EFLocationsRepository>();
        builder.Services.AddScoped<IDepartmentRepository, EFDepartmentsRepository>();
    }

    WebApplication app = builder.Build();

    app.UseExceptionMiddleware();

    app.UseSerilogRequestLogging(options =>
    {
        options.GetLevel = (httpContext, elapsed, ex) =>
        {
            if (ex != null || httpContext.Response.StatusCode >= 500)
                return LogEventLevel.Error;

            if (httpContext.Response.StatusCode >= 400)
                return LogEventLevel.Warning;

            return LogEventLevel.Information;
        };

        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            var locationId = httpContext.Request.RouteValues["locationId"]?.ToString()
                             ?? httpContext.Request.RouteValues["id"]?.ToString();
            if (!string.IsNullOrEmpty(locationId) &&
                httpContext.Request.Path.StartsWithSegments("/locations", StringComparison.OrdinalIgnoreCase))
            {
                diagnosticContext.Set("LocationId", locationId);
            }

            var departmentId = httpContext.Request.RouteValues["departmentId"]?.ToString()
                               ?? httpContext.Request.RouteValues["id"]?.ToString();
            if (!string.IsNullOrEmpty(departmentId) &&
                httpContext.Request.Path.StartsWithSegments("/departments", StringComparison.OrdinalIgnoreCase))
            {
                diagnosticContext.Set("DepartmentId", departmentId);
            }
        };
    });

    app.MapGet("/", () => "DirectoryService is running!");

    app.MapGet("/health", () => Results.Ok(new
    {
        status = "healthy",
        timestamp = DateTimeOffset.UtcNow
    }));

    app.MapControllers();

    if (!app.Environment.IsProduction())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}
