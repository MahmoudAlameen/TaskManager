using AutoMapper;
using Taskmanager.Application.Interfaces.Repositories;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Contracts.Persistence;
using TaskManager.Application.Contracts.Services;
using TaskManager.Application.DTOs.Projects;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProjectService(
        IProjectRepository repository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProjectDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var projects = await _repository.GetAllAsync(cancellationToken);

        return _mapper.Map<IEnumerable<ProjectDto>>(projects);
    }

    public async Task<ProjectDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _repository.GetByIdAsync(id, cancellationToken);


        if (project is null)
        {
            throw new NotFoundException(nameof(Project), id);
        }
        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto, CancellationToken cancellationToken = default)
    {
        var project = _mapper.Map<Project>(dto);

        project.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(project, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProjectDto dto, CancellationToken cancellationToken = default)
    {
        var project = await _repository.GetByIdAsync(id, cancellationToken);

        if (project is null)
            throw new NotFoundException(nameof(Project), id);

        _mapper.Map(dto, project);

        _repository.Update(project);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _repository.GetByIdAsync(id, cancellationToken);

        if (project is null)
            throw new NotFoundException(nameof(Project), id);

        _repository.Delete(project);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}