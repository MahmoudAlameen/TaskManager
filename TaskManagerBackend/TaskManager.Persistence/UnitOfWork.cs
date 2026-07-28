using Taskmanager.Application.Interfaces.Repositories;
using TaskManager.Persistence.Context;

namespace TaskManager.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly TaskManagerDbContext _context;

    public UnitOfWork(TaskManagerDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}