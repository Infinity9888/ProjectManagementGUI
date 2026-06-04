using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementGUI
{
    public class Project
    {
        public string Name { get; set; }
        public List<Task> Tasks { get; set; }

        public Project() { Name = "New Project"; Tasks = new List<Task>(); }
        public Project(string name) { Name = name; Tasks = new List<Task>(); }

        public void AddTask(Task task) => Tasks.Add(task);
        public void ShowProjectStatus() => Console.WriteLine($"Project {Name} has {Tasks.Count} tasks.");
    }
}
