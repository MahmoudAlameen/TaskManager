using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Contracts.Services;
using TaskManager.Application.DTOs.TaskItems;
using TaskManager.Domain.Shared;

namespace TaskManager.Presentation.Controllers;

[ApiController]
[Route("api/task-items")]
public class TaskItemsController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;

    public TaskItemsController(ITaskItemService taskItemService)
    {
        _taskItemService = taskItemService;
    }

    /// <summary>
    /// Get all task items or filter by status.
    /// </summary>
    [HttpGet("")]
    public async Task<IActionResult> GetAll(
        [FromQuery] TaskItemStatus? status,
        CancellationToken cancellationToken)
    {
        if (status.HasValue)
        {
            var filteredTaskItems = await _taskItemService.GetByStatusAsync(
                status.Value,
                cancellationToken);

            return Ok(filteredTaskItems);
        }

        var taskItems = await _taskItemService.GetAllAsync(cancellationToken);

        return Ok(taskItems);
    }

    /// <summary>
    /// Get task item by id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemService.GetByIdAsync(
            id,
            cancellationToken);

        if (taskItem is null)
            return NotFound();

        return Ok(taskItem);
    }

    /// <summary>
    /// Create a new task item.
    /// </summary>
    [HttpPost("")]
    public async Task<IActionResult> Create(
        [FromBody] CreateTaskItemDto dto,
        CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemService.CreateAsync(
            dto,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = taskItem.Id },
            taskItem);
    }

    /// <summary>
    /// Update an existing task item.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateTaskItemDto dto,
        CancellationToken cancellationToken)
    {
        var updated = await _taskItemService.UpdateAsync(
            id,
            dto,
            cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Delete a task item.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var deleted = await _taskItemService.DeleteAsync(
            id,
            cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}