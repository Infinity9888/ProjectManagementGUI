using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementGUI
{
    public sealed class OfficeWorker : Employee
    {
        public string CurrentSkill { get; set; }
        public Task CurrentTask { get; set; }

        public OfficeWorker() : base() { CurrentSkill = "unknown"; }
        public OfficeWorker(string name, string email, double salary, string currentSkill) : base(name, email, salary)
        {
            CurrentSkill = currentSkill;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Current Skill: {CurrentSkill}");
        }

        public void RecieveTask(Task task) => CurrentTask = task;

        public override void WorkRoutine()
        {
            if (CurrentTask != null)
            {
                CurrentTask.StartTask();
                Console.WriteLine($"{Name} is working on task: {CurrentTask.Title}");
            }
            else
            {
                Console.WriteLine($"{Name} has no current task.");
            }
        }

        public void LearnNewSkill(string newSkill) => CurrentSkill = newSkill;
        public void ReportTaskCompletion()
        {
            if (CurrentTask != null) CurrentTask.CompleteTask();
        }
    }
}
