using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Helpers;
using TodoApi.Models.Tasks;
using TodoApi.Services;
using TodoApi.Validators;

namespace TodoApi.Controllers;

[ApiController]
[Authorize]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Lists all tasks
    /// </summary>
    /// <returns>The list of tasks</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<TaskDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List()
    {
        var tasks = await _taskService.ListAsync(User.GetUserId());
        return Ok(tasks);
    }

    /// <summary>
    /// Gets a task by id
    /// </summary>
    /// <param name="id">The id of the task</param>
    /// <returns>The task</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id)
    {
        var task = await _taskService.GetAsync(User.GetUserId(), id);

        if (task is null)
            return NotFound(new ErrorResult("Task not found."));

        return Ok(task);
    }

    /// <summary>
    /// Creates a new task
    /// </summary>
    /// <param name="request">The create task request</param>
    /// <returns>The created task</returns>
    [HttpPost]
    [ValidateRequest<CreateTaskRequest>]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        var task = await _taskService.CreateAsync(User.GetUserId(), request);

        return CreatedAtAction(nameof(Get), new { id = task.Id }, task);
    }

    /// <summary>
    /// Updates a task
    /// </summary>
    /// <param name="id">The id of the task</param>
    /// <param name="request">The update task request</param>
    /// <returns>The updated task</returns>
    [HttpPut("{id:int}")]
    [ValidateRequest<UpdateTaskRequest>]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
    {
        var task = await _taskService.UpdateAsync(User.GetUserId(), id, request);

        if (task is null)
            return NotFound(new ErrorResult("Task not found."));

        return Ok(task);
    }

    /// <summary>
    /// Deletes a task
    /// </summary>
    /// <param name="id">The id of the task</param>
    /// <returns>The deleted task</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _taskService.DeleteAsync(User.GetUserId(), id);

        if (!deleted)
            return NotFound(new ErrorResult("Task not found."));

        return NoContent();
    }
}
