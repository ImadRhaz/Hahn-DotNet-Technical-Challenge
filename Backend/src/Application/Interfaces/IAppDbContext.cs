using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;

namespace TaskManager.Application.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<TaskItem> Tasks { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}