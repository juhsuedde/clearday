using System.Text.Json;
using ClearDay.App.Models;

namespace ClearDay.App.Persistence;

public class JsonTaskRepository
{
    private const string FilePath = "tasks.json";

    public List<TaskItem> Load()
    {
        if (!File.Exists(FilePath))
            return new List<TaskItem>();

        var json = File.ReadAllText(FilePath);

        if (string.IsNullOrWhiteSpace(json))
            return new List<TaskItem>();

        return JsonSerializer.Deserialize<List<TaskItem>>(json)
               ?? new List<TaskItem>();
    }

    public void Save(List<TaskItem> tasks)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        var json = JsonSerializer.Serialize(tasks, options);
        File.WriteAllText(FilePath, json);
    }
}