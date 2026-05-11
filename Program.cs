using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TeamTaskManager
{
    public enum TaskStatus { New, InProgress, Done }

    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public TaskStatus Status { get; set; } = TaskStatus.New;
    }

    public static class FileService
    {
        private const string FileName = "tasks.json";

        public static List<TaskItem> Load()
        {
            if (!File.Exists(FileName)) return new List<TaskItem>();
            string json = File.ReadAllText(FileName);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }

        public static void Save(List<TaskItem> tasks)
        {
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FileName, json);
        }
    }

    public class TaskController
    {
        private List<TaskItem> tasks;

        public TaskController()
        {
            tasks = FileService.Load();
        }

        public void AddTask(string title, string description)
        {
            int id = tasks.Count == 0 ? 1 : tasks.Max(t => t.Id) + 1;
            tasks.Add(new TaskItem { Id = id, Title = title, Description = description });
            FileService.Save(tasks);
        }

        public void ShowTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Список задач порожній.");
                return;
            }

            foreach (var t in tasks)
                Console.WriteLine($"{t.Id}: {t.Title} [{t.Status}] - {t.Description}");
        }

        public void ChangeStatus(int id, TaskStatus status)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.Status = status;
                FileService.Save(tasks);
                Console.WriteLine("Статус змінено.");
            }
            else Console.WriteLine("Задачу не знайдено.");
        }

        public void DeleteTask(int id)
        {
            int removed = tasks.RemoveAll(t => t.Id == id);
            if (removed > 0)
            {
                FileService.Save(tasks);
                Console.WriteLine("Задачу видалено.");
            }
            else Console.WriteLine("Задачу не знайдено.");
        }

        public void FindTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
                Console.WriteLine($"{task.Id}: {task.Title} [{task.Status}] - {task.Description}");
            else
                Console.WriteLine("Задачу не знайдено.");
        }
    }

    class Program
    {
        static void Main()
        {
            var controller = new TaskController();

            while (true)
            {
                Console.WriteLine("\n--- Меню ---");
                Console.WriteLine("1. Додати задачу");
                Console.WriteLine("2. Показати всі задачі");
                Console.WriteLine("3. Змінити статус");
                Console.WriteLine("4. Видалити задачу");
                Console.WriteLine("5. Пошук задачі за ID");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Назва: ");
                        string title = Console.ReadLine() ?? "";
                        Console.Write("Опис: ");
                        string desc = Console.ReadLine() ?? "";
                        controller.AddTask(title, desc);
                        break;

                    case "2":
                        controller.ShowTasks();
                        break;

                    case "3":
                        Console.Write("ID: ");
                        if (int.TryParse(Console.ReadLine(), out int idStatus))
                        {
                            Console.Write("Статус (0-New,1-InProgress,2-Done): ");
                            if (int.TryParse(Console.ReadLine(), out int s))
                                controller.ChangeStatus(idStatus, (TaskStatus)s);
                        }
                        break;

                    case "4":
                        Console.Write("ID: ");
                        if (int.TryParse(Console.ReadLine(), out int idDel))
                            controller.DeleteTask(idDel);
                        break;

                    case "5":
                        Console.Write("ID: ");
                        if (int.TryParse(Console.ReadLine(), out int idFind))
                            controller.FindTask(idFind);
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}