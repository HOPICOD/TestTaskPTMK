using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestTask
{
    class MainProgram
    {
        static void Main(string[] args)
        {

            string mode = args[0];
            var employeeService = new EmployeeServices();
            switch (mode)
            {
                case "1":
                    DisplayHelp();
                    EmployeeServices.CreateEmployeesTable();
                    break;
                case "2":
                    if (args.Length == 4)
                    {
                        DisplayHelp();
                        EmployeeServices.AddEmployee(args[1], args[2], args[3]);
                    }
                    else
                    {
                        Console.WriteLine("Usage: myApp 2 \"Ivanov Petr Sergeevich\" 2009-07-12 Male");
                        Console.WriteLine("Example: TestTask.exe 2 \"Ivanov Petr Sergeevich\" \"2009-07-12\" \"Male\"");
                    }
                    break;
                case "3":
                    DisplayHelp();
                    EmployeeServices.DisplayUniqueEmployeesSorted();
                    break;
                case "4":
                    DisplayHelp();
                    employeeService.GenerateTestData();
                    break;
                case "5":
                    DisplayHelp();
                    employeeService.GetMaleEmployeesWithFLastName();
                    break;
                case "6":
                    employeeService.SearchWithPartialIndex();
                    break;
                default:
                    Console.WriteLine($"Error: Unknown mode '{mode}'");
                    DisplayHelp();
                    break;
            }

            }
            static void DisplayHelp()
        {
            Console.WriteLine("Test task. Bahmetov Kirill Alexeyevich");
            Console.WriteLine("Usage: TestTask.exe <mode> [parameters]\n");
            Console.WriteLine("Modes:");
            Console.WriteLine(" [1] - Create employees table, Example: TestTask.exe 1");
            Console.WriteLine(" [2] - Add new employee, Example: TestTask.exe 2 \"Ivanov Petr Sergeevich\" \"2009-07-12\" \"Male\"");
            Console.WriteLine(" [3] - Show unique employees, Example: TestTask.exe 3");
            Console.WriteLine(" [4] - Generate 1.000.000 unique employees and 100 male employees with last name starting with \'F\', Example: TestTask.exe 4");
            Console.WriteLine(" [5] - Get male employees with last name starting with \'F\', Example: TestTask.exe 5");
            Console.WriteLine(" [5] - Get male employees with last name starting with \'F\' with partial index, Example: TestTask.exe 6");
        }

        }
}
