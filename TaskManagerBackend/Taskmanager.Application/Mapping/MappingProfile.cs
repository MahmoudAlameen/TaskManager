using AutoMapper;
using TaskManager.Application.DTOs.Projects;
using TaskManager.Application.DTOs.TaskItems;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Project
        CreateMap<Project, ProjectDto>();

        CreateMap<CreateProjectDto, Project>();

        CreateMap<UpdateProjectDto, Project>();

        // TaskItem
        CreateMap<TaskItem, TaskItemDto>();

        CreateMap<CreateTaskItemDto, TaskItem>();

        CreateMap<UpdateTaskItemDto, TaskItem>();
    }
}