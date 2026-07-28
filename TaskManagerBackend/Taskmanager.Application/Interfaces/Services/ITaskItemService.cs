using TaskManager.Application.DTOs.TaskItems;
using TaskManager.Domain.Shared;

namespace TaskManager.Application.Contracts.Services;

public interface ITaskItemService
{
    Task<IEnumerable<TaskItemDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TaskItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IEnumerable<TaskItemDto>> GetByProjectIdAsync(
        int projectId,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<TaskItemDto>> GetByStatusAsync(
        TaskItemStatus status,
        CancellationToken cancellationToken = default);

    Task<TaskItemDto> CreateAsync(
        CreateTaskItemDto dto,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        int id,
        UpdateTaskItemDto dto,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}