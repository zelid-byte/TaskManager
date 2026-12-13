using TaskManager.Models;

namespace TaskManager.Services;

public class TaskService : ITaskService
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public List<TaskItem> GetTasks()
    {
        lock (_lock)
            {
            return _tasks.ToList();
            }
    }

    public TaskItem? GetTask(int id)
    {
        lock (_lock)
            {
            return _tasks.FirstOrDefault(x => x.Id == id);
            }
    }
    

    public TaskItem CreateTask(CreateTaskRequest request)
    {
        lock (_lock)
        {
            var task = new TaskItem
            {
                Id = _nextId++,
                Description = request.Description,
                Title = request.Title,
                CreatedAt = DateTime.UtcNow
            };
            _tasks.Add(task);
            return task;
        }
    }

    public TaskItem? UpdateTask(int id, UpdateTaskRequest request)
    {
        lock (_lock)
        {
           
                var task = _tasks.FirstOrDefault(x => x.Id == id);
                if (task == null)
                    return null;
                task.Title = request.Title;
                task.Description = request.Description;
                task.Status=request.Status;
                return task;
            
            
        }
    }

    public bool DeleteTask(int id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(x => x.Id == id);
            if (task == null)
                return false;
            _tasks.Remove(task);
            return true;
        }
    }
    

}