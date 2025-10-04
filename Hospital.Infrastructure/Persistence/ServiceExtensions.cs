using Hospital.Application.Services.Contracts;
using Hospital.Application.Services.Implementation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hospital.Infrastructure.Persistence
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Load the assembly where your Application services live
            var assembly = typeof(IAuthService).Assembly;

            foreach (var type in assembly.GetTypes())
            {
                var interfaceType = type.GetInterface("I" + type.Name);
                if (interfaceType != null)
                {
                    services.AddScoped(interfaceType, type);
                }
            }

            return services;
        }
    }
}
