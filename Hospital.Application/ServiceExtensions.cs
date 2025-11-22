using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Hospital.Application.Services.Contracts;

namespace Hospital.Application
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Use a type from Application assembly
            var assembly = Assembly.GetAssembly(typeof(IAuthService));

            foreach (var type in assembly.GetTypes())
            {
                if (!type.IsClass || type.IsAbstract)
                    continue;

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
