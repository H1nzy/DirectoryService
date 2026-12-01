using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using DirectoryService.Infrastructure;
using DirectoryService.Application;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Npgsql;
using Dapper;
using DirectoryService.Web;
using Shared;
using Microsoft.AspNetCore.OpenApi; // Пространство имен для OpenApiOptions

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
        // Если тип схемы - Errorr, то называем её "Error"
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

            // Создаём коллекцию Errors (подставь свой конструктор/метод, если он отличается от new Errors(errors))
            var errorCollection = new Errors(errors);
            var envelope = Envelope.Error(errorCollection);

            return new BadRequestObjectResult(envelope);
        };
    });
builder.Services.AddScoped<CreateLocationUseCase>();
builder.Services.AddScoped<CreateLocationValidator>();
builder.Services.AddScoped<UpdateLocationValidator>();
builder.Services.AddScoped<CreateDepartmentUseCase>();
builder.Services.AddScoped<CreateDepartmentValidator>();
builder.Services.AddScoped<UpdateDepartmentUseCase>();
builder.Services.AddScoped<UpdateLocationUseCase>();
builder.Services.AddScoped<IDepartmentLocationRepository, EFDepartmentLocationRepository>();
builder.Services.AddScoped<LinkLocationUseCase>();
builder.Services.AddScoped<UnLinkLocationUseCase>();
builder.Services.AddScoped<UpdateDepartmentValidator>();

string repositoryType = "EF";
if (repositoryType == "EF")
{
    builder.Services.AddScoped<ILocationRepository, EFLocationsRepository>();
    builder.Services.AddScoped<IDepartmentRepository, EFDepartmentsRepository>();
}
/*
else if (repositoryType == "Dapper")
{
     SqlMapper.AddTypeHandler(new DepartmentSlugTypeHandler());

    builder.Services.AddScoped<IDbConnection>(sp => new NpgsqlConnection(connectionString));
    builder.Services.AddScoped<ILocationRepository, DapperLocationRepository>();
    builder.Services.AddScoped<IDepartmentRepository, DapperDepartmentRepository>();
}
*/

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
    app.MapOpenApi();              // /openapi/v1.json
    app.MapScalarApiReference();   // /scalar/v1
}
await app.RunAsync();