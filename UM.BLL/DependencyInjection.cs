using Microsoft.Extensions.DependencyInjection;
using UM.BLL.Services;
using UM.BLL.Services.Interfaces;

namespace UM.BLL
{
    /// <summary>
    /// Provides extension methods to register Business Logic Layer (BLL) dependencies.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers application business services into the dependency injection container.
        /// </summary>
        /// <param name="services">The generic IServiceCollection.</param>
        /// <returns>The configured IServiceCollection.</returns>
        public static IServiceCollection AddBLLServices(this IServiceCollection services)
        {
            // Register Services
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
