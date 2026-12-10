using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
namespace DirectoryService.Application;
using FluentValidation;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
       services.AddValidatorsFromAssembly(typeof(DependencyInjectionExtensions).Assembly);

        return services;
    }
}