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
            Console.WriteLine("=== ClearDay: Seu foco começa aqui ===");
            Console.WriteLine("1. Adicionar Tarefa");
            Console.WriteLine("2. Listar Tarefas");
            Console.WriteLine("3. Concluir Tarefa");
            Console.WriteLine("0. Sair");
            Console.Write("\nEscolha uma opção: ");

            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.Write("Título da tarefa: ");
                    var title = Console.ReadLine();
                    taskService.AddTask(title ?? "");
                    break;

                case "2":
                    ShowTasks(taskService);
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    break;

                case "3":
                    CompleteTaskFlow(taskService);
                    break;

                case "0":
                    return;
            }
        }
    }

    private static void ShowTasks(ITaskService taskService)
    {
        var tasks = taskService.GetAllTasks();
        if (!tasks.Any())
        {
            Console.WriteLine("Sua lista está vazia!");
            return;
        }

        for (int i = 0; i < tasks.Count; i++)
        {
            var task = tasks[i];
            var statusIcon = task.Status == TodoStatus.Completed ? "[X]" : "[ ]";
            // Exibimos (i + 1) para que a lista comece em 1 e não em 0
            Console.WriteLine($"{i + 1}. {statusIcon} {task.Title}");
        }
    }

    private static void CompleteTaskFlow(ITaskService taskService)
    {
        var tasks = taskService.GetAllTasks();
        ShowTasks(taskService);
        
        if (!tasks.Any()) return;

        Console.Write("\nDigite o NÚMERO da tarefa que deseja concluir: ");
        if (int.TryParse(Console.ReadLine(), out var index) && index > 0 && index <= tasks.Count)
        {
            // Pegamos o ID real baseado na posição da lista que o usuário escolheu
            var taskId = tasks[index - 1].Id;
            taskService.CompleteTask(taskId);
            Console.WriteLine("Tarefa marcada como concluída!");
        }
        else
        {
            Console.WriteLine("Número inválido.");
        }
        Console.ReadKey();
    }
}