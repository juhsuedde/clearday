using ClearDay.App.Interfaces;
using ClearDay.App.Enums;

namespace ClearDay.App.Utils;

public static class Menu
{
    public static void Show(ITaskService taskService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ClearDay ===");
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. List tasks");
            Console.WriteLine("3. Complete task");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect an option: ");

            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.Write("Task title: ");
                    var title = Console.ReadLine();
                    taskService.AddTask(title ?? "");
                    break;

                case "2":
                    var tasks = taskService.GetAllTasks();
                    if (!tasks.Any()) Console.WriteLine("No tasks found.");
                    
                    foreach (var task in tasks)
                    {
                        var statusIcon = task.Status == TodoStatus.Completed ? "[X]" : "[ ]";
                        Console.WriteLine($"{task.Id} | {statusIcon} {task.Title}");
                    }
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Write("Enter Task ID to complete: ");
                    if (Guid.TryParse(Console.ReadLine(), out var id))
                    {
                        try { taskService.CompleteTask(id); }
                        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); Console.ReadKey(); }
                    }
                    break;

                case "0":
                    return;
            }
        }
    }
}