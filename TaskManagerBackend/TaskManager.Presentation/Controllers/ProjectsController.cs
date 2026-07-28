using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Contracts.Services;
using TaskManager.Application.DTOs.Projects;

namespace TaskManager.Presentation.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly ITaskItemService _taskItemService;

    public ProjectsController(
        IProjectService projectService,
        ITaskItemService taskItemService)
    {
        _projectService = projectService;
        _taskItemService = taskItemService;
    }

    /// <summary>
    /// Get all projects.
    /// </summary>
    [HttpGet("")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var projects = await _projectService.GetAllAsync(cancellationToken);

        return Ok(projects);
    }

    /// <summary>
    /// Get project by id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var project = await _projectService.GetByIdAsync(id, cancellationToken);

        if (project is null)
            return NotFound();

        return Ok(project);
    }

    /// <summary>
    /// Create a new project.
    /// </summary>
    [HttpPost("")]
    public async Task<IActionResult> Create(
        [FromBody] CreateProjectDto dto,
        CancellationToken cancellationToken)
    {
        var createdProject = await _projectService.CreateAsync(dto, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdProject.Id },
            createdProject);
    }

    /// <summary>
    /// Update an existing project.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateProjectDto dto,
        CancellationToken cancellationToken)
    {
        var updated = await _projectService.UpdateAsync(id, dto, cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Delete a project.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var deleted = await _projectService.DeleteAsync(id, cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Get all tasks that belong to a project.
    /// </summary>
    [HttpGet("{projectId:int}/tasks")]
    public async Task<IActionResult> GetProjectTasks(
        int projectId,
        CancellationToken cancellationToken)
    {
        var taskItems = await _taskItemService.GetByProjectIdAsync(
            projectId,
            cancellationToken);

        return Ok(taskItems);
    }
}