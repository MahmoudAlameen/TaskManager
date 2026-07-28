using TaskManager.Domain.Entities;
namespace TaskManager.Application.Contracts.Persistence;

public interface IProjectRepository
{
    Task<IEnumerable<Project>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Project project, CancellationToken cancellationToken = default);

    void Update(Project project);

    void Delete(Project project);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

}