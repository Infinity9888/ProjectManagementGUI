using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementGUI
{
    public abstract class Person
    {
        public string Name { get; set; }
        public string Email { get; set; }

        public static Person Head { get; set; }
        public Person Next { get; set; }

        public Person() { Name = "unknown"; Email = "unknown@domain.com"; }

        public Person(string name, string email) { Name = name; Email = email; }

        public virtual void DisplayInfo() => Console.WriteLine($"Name: {Name}, Email: {Email}");

        public void SignDocument() => Console.WriteLine($"{Name} has signed the document as person.");

        public void SendEmail(string message) => Console.WriteLine($"Email sent to {Email}: {message}");
        public void UpdateEmail(string newEmail) => Email = newEmail;
        public virtual void WorkRoutine() => Console.WriteLine($"{Name} is doing general person stuff.");

        public static void AddToList(Person newPerson)
        {
            if (Head == null) Head = newPerson;
            else
            {
                Person current = Head;
                while (current.Next != null) current = current.Next;
                current.Next = newPerson;
            }
        }

        public static void ViewList()
        {
            Console.WriteLine("\n --------- List ---------");
            Person current = Head;
            while (current != null)
            {
                current.DisplayInfo();
                current = current.Next;
            }
            Console.WriteLine("--------------------------------\n");
        }

        public static void SaveListToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                Person current = Head;
                while (current != null)
                {
                    writer.WriteLine($"{current.GetType().Name},{current.Name},{current.Email}");
                    current = current.Next;
                }
            }
            Console.WriteLine($"List saved to {filePath}");
        }

        public static void ReadListFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File {filePath} does not exist.");
                return;
            }

            Console.WriteLine($"List from {filePath}:");
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');
                    if (data.Length == 3)
                    {
                        Console.WriteLine($"Type: {data[0]}, Name: {data[1]}, Email: {data[2]}");
                    }
                }
            }
            Console.WriteLine("--------------------------------\n");
        }
    }
}
