using ClearDay.App.Enums;

namespace ClearDay.App.Models;

public class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public TaskItem(string title)
    {
        Id = Guid.NewGuid();
        Title = title;
        Status = TodoStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    // Construtor vazio necessário para desserialização do JSON
    private TaskItem() { }

    public void MarkAsCompleted()
    {
        if (Status == TodoStatus.Completed)
            return;

        Status = TodoStatus.Completed;
    }
}