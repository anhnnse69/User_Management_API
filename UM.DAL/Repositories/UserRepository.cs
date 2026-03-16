using Microsoft.EntityFrameworkCore;
using UM.DAL.Common;
using UM.DAL.Common.Interfaces;
using UM.DAL.Context;
using UM.DAL.Models;
using UM.DAL.Repositories.Interfaces;

namespace UM.DAL.Repositories
{
    /// <summary>
    /// Provides data access methods specifically for the <see cref="User"/> entity.
    /// </summary>
    public class UserRepository : RepositoryBase<User, Guid, AppDbContext>, IUserRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserRepository"/> class.
        /// </summary>
        /// <param name="dbContext">The database context instance.</param>
        /// <param name="unitOfWork">The unit of work for managing transactions.</param>
        public UserRepository(AppDbContext dbContext, IUnitOfWork<AppDbContext> unitOfWork)
            : base(dbContext, unitOfWork)
        {
        }

        /// <inheritdoc />
        public async Task<bool> IsEmailExistAsync(string email)
        {
            return await FindByCondition(u => u.Email == email).AnyAsync();
        }
    }
}