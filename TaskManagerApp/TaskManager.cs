using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TaskManagerApp
{
    public class TaskManager
    {
        private List<TaskItem> tasks = new List<TaskItem>();
        private int nextId = 1;
        private const string FileName = "tasks.json";

        public void AddTask(string title, string description, DateTime dueDate)
        {
            var task = new TaskItem
            {
                Id = nextId++,
                Title = title,
                Description = description,
                DueDate = dueDate,
                IsDone = false
            };
            tasks.Add(task);
            Console.WriteLine("Task added.");
        }

        public void ListTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks.");
                return;
            }

            foreach (var task in tasks)
            {
                Console.WriteLine(task);
            }
        }

        public void CompleteTask(int id)
        {
            var task = tasks.Find(t => t.Id == id);
            if (task != null)
            {
                task.IsDone = true;
                Console.WriteLine("Task marked as done.");
            }
            else
            {
                Console.WriteLine("Task not found.");
            }
        }

        public void DeleteTask(int id)
        {
            var task = tasks.Find(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                Console.WriteLine("Task deleted.");
            }
            else
            {
                Console.WriteLine("Task not found.");
            }
        }

        public void Save()
        {
            var json = JsonSerializer.Serialize(tasks);
            File.WriteAllText(FileName, json);
            Console.WriteLine("Tasks saved.");
        }

        public void Load()
        {
            if (File.Exists(FileName))
            {
                var json = File.ReadAllText(FileName);
                tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
                nextId = (tasks.Count > 0) ? tasks[^1].Id + 1 : 1;
                Console.WriteLine("Tasks loaded.");
            }
        }
    }
}
