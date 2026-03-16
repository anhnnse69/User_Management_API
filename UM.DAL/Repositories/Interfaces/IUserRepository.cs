using UM.DAL.Common.Interfaces;
using UM.DAL.Context;
using UM.DAL.Models;

namespace UM.DAL.Repositories.Interfaces
{
    /// <summary>
    /// Defines the contract for the user repository.
    /// Provides specific data access operations for the <see cref="User"/> entity, 
    /// along with standard asynchronous repository methods inherited from <see cref="IRepositoryBaseAsync{T, K, TContext}"/>.
    /// </summary>
    public interface IUserRepository : IRepositoryBaseAsync<User, Guid, AppDbContext>
    {
        /// <summary>
        /// Checks asynchronously whether a specific email address already exists in the database.
        /// </summary>
        /// <param name="email">The email address to verify.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. 
        /// The task result contains <c>true</c> if the email exists; otherwise, <c>false</c>.
        /// </returns>
        Task<bool> IsEmailExistAsync(string email);
    }
}