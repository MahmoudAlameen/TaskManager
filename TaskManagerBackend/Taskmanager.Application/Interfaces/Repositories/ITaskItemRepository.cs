using TaskManager.Domain.Entities;
using TaskManager.Domain.Shared;

namespace TaskManager.Application.Contracts.Persistence;

public interface ITaskItemRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IEnumerable<TaskItem>> GetByProjectIdAsync(
        int projectId,
        CancellationToken cancellationToken = default);

    Task AddAsync(TaskItem task, CancellationToken cancellationToken = default);

    void Update(TaskItem task);

    void Delete(TaskItem task);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    public  Task<IEnumerable<TaskItem>> GetByStatusAsync(
    TaskItemStatus status,
    CancellationToken cancellationToken = default);

}