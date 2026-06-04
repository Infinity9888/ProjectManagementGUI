using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementGUI
{
    public class Client : Person
    {
        public string CompanyName { get; set; }
        public Project RequestedProject { get; set; }

        public Client() : base() { CompanyName = "unknown"; }

        public Client(string name, string email, string companyName) : base(name, email)
        {
            CompanyName = companyName;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Company Name: {CompanyName}");
        }

        public override void WorkRoutine() => Console.WriteLine($"{Name} is attending meetings for {CompanyName}.");

        public void RequestProject(string projectName)
        {
            RequestedProject = new Project(projectName);
            Console.WriteLine($"{Name} requested project: {projectName}");
        }

        public void PayInvoice(double amount) => Console.WriteLine($"{Name} paid {amount}");
        public void ProvideFeedback(string feedback) => Console.WriteLine($"Client feedback: {feedback}");
    }
}
