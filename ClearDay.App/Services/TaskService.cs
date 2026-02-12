using ClearDay.App.Models;
using ClearDay.App.Persistence;
using ClearDay.App.Interfaces;


namespace ClearDay.App.Services;

public class TaskService : ITaskService
{
    private readonly List<TaskItem> _tasks;
    private readonly JsonTaskRepository _repository;

    public TaskService()
    {
        _repository = new JsonTaskRepository();
        _tasks = _repository.Load();
    }

    public void AddTask(string title)
    {
        var task = new TaskItem(title);
        _tasks.Add(task);
        _repository.Save(_tasks);
    }

    public IReadOnlyList<TaskItem> GetAllTasks()
        => _tasks.AsReadOnly();

    public void CompleteTask(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);

        if (task is null)
            return;

        task.MarkAsCompleted();
        _repository.Save(_tasks);
    }
}