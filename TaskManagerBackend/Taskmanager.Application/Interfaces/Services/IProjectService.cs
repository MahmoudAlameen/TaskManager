using TaskManager.Application.DTOs.Projects;

namespace TaskManager.Application.Contracts.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ProjectDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ProjectDto> CreateAsync(CreateProjectDto dto, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, UpdateProjectDto dto, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}