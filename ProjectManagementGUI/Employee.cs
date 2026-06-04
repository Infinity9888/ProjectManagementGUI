using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementGUI
{
    public class Employee : Person
    {
        public double Salary { get; set; }

        public Employee() : base() { Salary = 0.0; }
        public Employee(string name, string email, double salary) : base(name, email) { Salary = salary; }

        public new void SignDocument() => Console.WriteLine($"{Name} has signed the document as employee.");

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Salary: {Salary}");
        }

        public override void WorkRoutine() => Console.WriteLine($"{Name} is working on assigned tasks.");

        public void RequestVacation() => Console.WriteLine($"{Name} requested vacation.");
        public void RecieveBonus(double bonus) => Salary += bonus;
    }
}
