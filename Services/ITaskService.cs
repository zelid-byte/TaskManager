using TaskManager.Models;

namespace TaskManager.Services;

public interface ITaskService
{
    List<TaskItem> GetTasks();
    TaskItem? GetTask(int id);
    TaskItem CreateTask(CreateTaskRequest request);
    TaskItem? UpdateTask(int id, UpdateTaskRequest request);
    bool DeleteTask(int id);
}