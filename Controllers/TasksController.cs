using Microsoft.AspNetCore.Mvc;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public ActionResult<List<TaskItem>> GetTasks()
    {
        var tasks = _taskService.GetTasks();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public ActionResult<TaskItem> GetTask(int id)
    {
        if (id <= 0)
            return BadRequest();
        var task = _taskService.GetTask(id);
        if (task == null)
            return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> PostTask(CreateTaskRequest createTaskRequest)
    {
        var createdTask = _taskService.CreateTask(createTaskRequest);
        return CreatedAtAction(nameof(GetTask), new { id = createdTask.Id }, createdTask);
    }

    [HttpPut("{id}")]
    public ActionResult<TaskItem> PutTask(int id, UpdateTaskRequest updateTaskRequest)
    {
        if (id <= 0)
            return BadRequest();
        var updatedTask = _taskService.UpdateTask(id, updateTaskRequest);
        if (updatedTask == null)
            return NotFound();
        return Ok(updatedTask);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteTask(int id)
    {
        if (id <= 0)
            return BadRequest();
        var deletedTask = _taskService.DeleteTask(id);
        if (!deletedTask) return NotFound();
        return NoContent();
    }
}