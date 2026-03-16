using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UM.DAL.Common;
using UM.DAL.Common.Interfaces;
using UM.DAL.Context;
using UM.DAL.Repositories;
using UM.DAL.Repositories.Interfaces;

namespace UM.DAL
{
    /// <summary>
    /// Provides extension methods to register Data Access Layer (DAL) dependencies.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers DbContext, UnitOfWork, and Repositories into the dependency injection container.
        /// </summary>
        /// <param name="services">The generic IServiceCollection.</param>
        /// <param name="connectionString">The database connection string.</param>
        /// <returns>The configured IServiceCollection.</returns>
        public static IServiceCollection AddDALServices(this IServiceCollection services, string connectionString)
        {
            // 1. Add DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));
            // 2. Register UnitOfWork & Repositories
            services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));
            services.AddScoped<IUserRepository, UserRepository>();
            return services;
        }
    }
}
