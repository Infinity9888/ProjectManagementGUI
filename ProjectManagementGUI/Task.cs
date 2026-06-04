using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementGUI
{
    public class Task
    {
        public string Title { get; set; }
        public string Status { get; set; }

        public Task() { Title = "New Task"; Status = "To Do"; }
        public Task(string title) { Title = title; Status = "To Do"; }

        public void StartTask() => Status = "In Progress";
        public void CompleteTask() => Status = "Completed";
        public void PrintTask() => Console.WriteLine($"Task: {Title}, Status: {Status}");
    }
}
