using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using DirectoryService.Infrastructure;
using DirectoryService.Application;
using Microsoft.AspNetCore.Mvc;
using DirectoryService.Web;
using Shared;
using Microsoft.AspNetCore.OpenApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options
    .UseNpgsql(connectionString)
    .UseSnakeCaseNamingConvention());

builder.Services.AddOpenApi(options =>
{
    options.CreateSchemaReferenceId = (type) =>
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

builder.Services.AddCore();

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
