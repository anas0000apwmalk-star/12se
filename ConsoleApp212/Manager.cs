using System;
using res_user;

namespace ConsoleApp212
{
    internal class Manager : User
    {
        private Employee[] employees;
        private int employeeCount;

        private Report[] reporters;
        private int reportCount;

        public Manager(string username, string password) : base(username , password)
        {
            employees = new Employee[3];
            employeeCount = 0;

            reporters = new Report[3];
            reportCount = 0;
        }

        public override string GetRole()
        {
            return "Manager";
        }

        public override void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Manager Menu ---");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Add Report");
                Console.WriteLine("3. Employees Data");
                Console.WriteLine("4. Logout");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    AddEmployee();
                }
                else if (choice == "2")
                {
                    AddReport();
                }
                else if (choice == "3")
                {
                    employee_data();
                }
                else if (choice == "4")
                {
                    Console.WriteLine("Logging out...");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice, please try again.");
                }
            }
        }

        private void AddEmployee()
        {
            if (employeeCount >= employees.Length)
            {
                Console.WriteLine("Cannot add more employees. The system is full.");
                return;
            }

            Console.Write("Enter new employee username: ");
            string username = Console.ReadLine();
            Console.Write("Enter new employee password: ");
            string password = Console.ReadLine();

            if (FindEmployee(username) != null)
            {
                Console.WriteLine("An employee with this username already exists.");
                return;
            }

            employees[employeeCount] = new Employee(username, password);
            employeeCount++;
            Console.WriteLine("Employee added successfully.");
        }

        public Employee FindEmployee(string username)
        {
            for (int i = 0; i < employeeCount; i++)
            {
                if (employees[i].Username == username)
                {
                    return employees[i];
                }
            }
            return null;
        }

        public Employee FindEmployee(string username, string password)
        {
            var emp = FindEmployee(username);

            if (emp != null && emp.Password == password)
            {
                return emp;
            }
            return null;
        }
        private  void AddReport()
        {
            if (reportCount >= reporters.Length)
            {
                Console.WriteLine("Cannot add more reporters. The system is full.");
                return;
            }

            Console.Write("Enter new Report username: ");
            string username = Console.ReadLine();
            Console.Write("Enter new Report password: ");
            string password = Console.ReadLine();

            if (Findreport(username) != null)
            {
                Console.WriteLine("An report with this username already exists.");
                return;
            }

            reporters[reportCount] = new Report(username, password);
            reportCount++;
            Console.WriteLine("Report added successfully.");
        }
        public Report Findreport(string username, string password)
        {
            var emp = Findreport(username);

            if (emp != null && emp.Password == password)
            {
                return emp;
            }
            return null;
        }
        public Report Findreport(string username)
        {
            for (int i = 0; i < reportCount; i++)
            {
                if (reporters[i].Username == username)
                {
                    return reporters[i];
                }
            }
            return null;
        }
        public static void employee_data()
        {
            for (int i = 0; i < Employee.employee_name.Length; i++)
            {
                if (Employee.employee_name[i] != null)
                {
                  Console.WriteLine("name Employee: " + Employee.employee_name[i] + "\t Password: " + Employee.employee_password[i] 
                  + "\tcreating date:" + Employee.date[i]);
                }
                else if (i == 0 )
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("There are no employees additional");
                    Console.ResetColor();
                }
            }  
        }
    }
}
