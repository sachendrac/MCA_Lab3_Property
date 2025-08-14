using System;
namespace PropertyExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.Name = "Sachendra";
            Console.WriteLine(emp.Name);
            emp.Name = "Sach";
            Console.WriteLine(emp.Name);
        }
    }
    class Employee
    {
        string name;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (value.Length > 5)
                    name = value;
                else
                    Console.WriteLine("Error: Length must be greater than 5");
            }

        }
    }
}
