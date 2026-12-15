using Domain;
using Microsoft.EntityFrameworkCore;

namespace Application
{
    public interface IAppDbContext
    {
        DbSet<Activity> Activities { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
