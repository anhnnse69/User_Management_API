using Microsoft.EntityFrameworkCore;

namespace UM.DAL.Common.Interfaces
{
    public interface IUnitOfWork<TContext> : IDisposable
    where TContext : DbContext
    {
        Task<int> CommitAsync();
    }
}
