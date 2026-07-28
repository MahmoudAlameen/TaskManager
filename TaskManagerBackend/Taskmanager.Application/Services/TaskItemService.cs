using AutoMapper;
using Taskmanager.Application.Interfaces.Repositories;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Contracts.Persistence;
using TaskManager.Application.Contracts.Services;
using TaskManager.Application.DTOs.TaskItems;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Shared;

namespace TaskManager.Application.Services;

public class TaskItemService : ITaskItemService
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TaskItemService(
        ITaskItemRepository taskItemRepository,
        IProjectRepository projectRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _taskItemRepository = taskItemRepository;
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TaskItemDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var taskItems = await _taskItemRepository.GetAllAsync(cancellationToken);

        return _mapper.Map<IEnumerable<TaskItemDto>>(taskItems);
    }

    public async Task<TaskItemDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var taskItem = await _taskItemRepository.GetByIdAsync(id, cancellationToken);

        if(taskItem is null) 
            throw new NotFoundException(nameof(TaskItem), id);
       
        return _mapper.Map<TaskItemDto>(taskItem);
    }

    public async Task<IEnumerable<TaskItemDto>> GetByProjectIdAsync(
        int projectId,
        CancellationToken cancellationToken = default)
    {
        var taskItems = await _taskItemRepository.GetByProjectIdAsync(projectId, cancellationToken);

        if(taskItems is null)
            throw new NotFoundException(nameof(TaskItem), projectId);

        return _mapper.Map<IEnumerable<TaskItemDto>>(taskItems);
    }

    public async Task<IEnumerable<TaskItemDto>> GetByStatusAsync(
        TaskItemStatus status,
        CancellationToken cancellationToken = default)
    {
        var taskItems = await _taskItemRepository.GetByStatusAsync(status, cancellationToken);

        return _mapper.Map<IEnumerable<TaskItemDto>>(taskItems);
    }

    public async Task<TaskItemDto> CreateAsync(
        CreateTaskItemDto dto,
        CancellationToken cancellationToken = default)
    {
        var projectExists = await _projectRepository.ExistsAsync(dto.ProjectId, cancellationToken);

        if (!projectExists)
            throw new KeyNotFoundException($"Project with id '{dto.ProjectId}' was not found.");

        var taskItem = _mapper.Map<TaskItem>(dto);

        await _taskItemRepository.AddAsync(taskItem, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TaskItemDto>(taskItem);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateTaskItemDto dto,
        CancellationToken cancellationToken = default)
    {
        var taskItem = await _taskItemRepository.GetByIdAsync(id, cancellationToken);

        if (taskItem is null)
            throw new NotFoundException(nameof(TaskItem), id);

        var projectExists = await _projectRepository.ExistsAsync(dto.ProjectId, cancellationToken);

        if (!projectExists)
            throw new KeyNotFoundException($"Project with id '{dto.ProjectId}' was not found.");

        _mapper.Map(dto, taskItem);

        _taskItemRepository.Update(taskItem);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var taskItem = await _taskItemRepository.GetByIdAsync(id, cancellationToken);

        if (taskItem is null)
            return false;

        _taskItemRepository.Delete(taskItem);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}