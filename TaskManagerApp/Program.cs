using System;

namespace TaskManagerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var manager = new TaskManager();
            manager.Load();

            while (true)
            {
                Console.WriteLine("\n1. Add Task\n2. List Tasks\n3. Complete Task\n4. Delete Task\n5. Save\n6. Exit");
                Console.Write("Choose an option: ");
                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.Write("Title: ");
                        var title = Console.ReadLine();
                        Console.Write("Description: ");
                        var desc = Console.ReadLine();
                        Console.Write("Due date (yyyy-mm-dd): ");
                        var dateStr = Console.ReadLine();
                        if (DateTime.TryParse(dateStr, out var dueDate))
                        {
                            manager.AddTask(title, desc, dueDate);
                        }
                        else
                        {
                            Console.WriteLine("Invalid date.");
                        }
                        break;

                    case "2":
                        manager.ListTasks();
                        break;

                    case "3":
                        Console.Write("Task ID to complete: ");
                        if (int.TryParse(Console.ReadLine(), out var completeId))
                        {
                            manager.CompleteTask(completeId);
                        }
                        break;

                    case "4":
                        Console.Write("Task ID to delete: ");
                        if (int.TryParse(Console.ReadLine(), out var deleteId))
                        {
                            manager.DeleteTask(deleteId);
                        }
                        break;

                    case "5":
                        manager.Save();
                        break;

                    case "6":
                        manager.Save();
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}