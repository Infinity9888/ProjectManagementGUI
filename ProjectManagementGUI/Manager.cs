using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementGUI
{
    public class Manager : Employee
    {
        public int TeamSize { get; set; }

        public Manager() : base() { TeamSize = 0; }
        public Manager(string name, string email, double salary, int teamSize) : base(name, email, salary)
        {
            TeamSize = teamSize;
        }

        public sealed override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Leaads team with {TeamSize} members");
        }

        public void AssignTask(Task task, OfficeWorker worker)
        {
            Console.WriteLine($"{Name} assigned task '{task.Title}' to {worker.Name}");
            worker.RecieveTask(task);
        }

        public override void WorkRoutine() => Console.WriteLine($"{Name} is managing the team.");

        public void HireWorker() => TeamSize++;
        public void ConductMeeting() => Console.WriteLine($"{Name} is conducting a meeting.");
    }
}