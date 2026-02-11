using ClearDay.App.Services;
using ClearDay.App.Utils;

// Injeção de dependência manual (simples para console)
var taskService = new TaskService();
Menu.Show(taskService);