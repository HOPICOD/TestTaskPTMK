using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Diagnostics;

namespace TestTask
{
    public class EmployeeServices
    {
        private readonly Random _random = new Random();

        // Массивы для генерации данных
        private readonly string[] _maleFirstNames = { "Ivan", "Petr", "Alexey", "Sergey", "Dmitry", "Andrey", "Mikhail", "Vladimir", "Nikolay", "Pavel" };
        private readonly string[] _femaleFirstNames = { "Anna", "Maria", "Elena", "Olga", "Tatyana", "Natalia", "Irina", "Svetlana", "Ekaterina", "Yulia" };
        private readonly string[] _maleLastNames = { "Ivanov", "Petrov", "Sidorov", "Smirnov", "Kuznetsov", "Popov", "Vasiliev", "Romanov", "Fedorov", "Morozov" };
        private readonly string[] _femaleLastNames = { "Ivanova", "Petrova", "Sidorova", "Smirnova", "Kuznetsova", "Popova", "Vasilieva", "Romanova", "Fedorova", "Morozova" };
        private readonly string[] _maleMiddleNames = { "Ivanovich", "Petrovich", "Sergeevich", "Alexandrovich", "Dmitrievich" };
        private readonly string[] _femaleMiddleNames = { "Ivanovna", "Petrovna", "Sergeevna", "Alexandrovna", "Dmitrievna" };
        public EmployeeServices() { }
        public static void CreateEmployeesTable()
        {
            try
            {
                using var context = new AppDbContext();

                Console.WriteLine("Creating employees table...");

               // Удаление текущей таблицы
                context.Database.EnsureDeleted();

               //Создание новой таблицы
                bool created = context.Database.EnsureCreated();

                if (created)
                {
                    Console.WriteLine("Table 'Employees' created successfully!");
                    Console.WriteLine("Table structure:");
                    Console.WriteLine("  - Id (INT, PRIMARY KEY, AUTO_INCREMENT)");
                    Console.WriteLine("  - FullName (VARCHAR(100), NOT NULL)");
                    Console.WriteLine("  - DateOfBirth (DATE, NOT NULL)");
                    Console.WriteLine("  - Gender (VARCHAR(10), NOT NULL)");
                }
                else
                {
                    Console.WriteLine("Table already exists.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        // Добавление сотрудника 
        public static void AddEmployee(string fullName, string dateOfBirthStr, string gender)
        {
            try
            {
                // Создаем контекст внутри метода
                using var context = new AppDbContext();

                // Парсим дату
                if (!DateOnly.TryParseExact(dateOfBirthStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly dateOfBirth))
                {
                    Console.WriteLine("Error: Invalid date format. Use YYYY-MM-DD");
                    return;
                }

                // Проверяем пол
                if (gender != "Male" && gender != "Female")
                {
                    Console.WriteLine("Error: Gender must be 'Male' or 'Female'");
                    return;
                }

                // Создаем объект Employee
                var employee = new Employee(fullName, dateOfBirth, gender);

                Console.WriteLine($"Created employee object: {employee.FullName}, Age: {employee.CalculateAge()}");

                // Отправляем объект в БД используя метод объекта
                employee.SaveToDatabase(context);

                Console.WriteLine("Employee added successfully!");
                Console.WriteLine($"ID: {employee.Id}");
                Console.WriteLine($"Full Name: {employee.FullName}");
                Console.WriteLine($"Date of Birth: {employee.DateOfBirth:yyyy-MM-dd}");
                Console.WriteLine($"Gender: {employee.Gender}");
                Console.WriteLine($"Age: {employee.CalculateAge()} years");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding employee: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }

                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
        // Вывод сотрудников 
        public static void DisplayUniqueEmployeesSorted()
        {
            try
            {
                using var context = new AppDbContext();

                var employees = context.Employees
                    .AsEnumerable() // Переключаемся на клиентскую сторону для группировки
                    .GroupBy(e => new { e.FullName, e.DateOfBirth }) // Группируем по ФИО+дата
                    .Select(g => g.First()) // Берем первую запись из каждой группы
                    .OrderBy(e => e.FullName) // Сортируем по ФИО
                    .ToList();

                if (employees.Count == 0)
                {
                    Console.WriteLine("No employees found in the database.");
                    return;
                }

                Console.WriteLine("Employees list:");
                Console.WriteLine($"{"Full Name",-30} {"Date of Birth",-15} {"Gender",-8} {"Age",-4}");
                Console.WriteLine(new string('-', 65));

                foreach (var employee in employees)
                {
                    Console.WriteLine($"{employee.FullName,-30} {employee.DateOfBirth,-15} {employee.Gender,-8} {employee.CalculateAge(),-4}");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error displaying employees: {ex.Message}");
            }
        }
        // Метод для генерации 1,000,000 строк + 100 строк с "F"
        public void GenerateTestData()
        {
            try
            {
                using var context = new AppDbContext();

                var allEmployees = new List<Employee>();

                Console.WriteLine("Starting data generation...");

                // 1. Генерация 1,000,000 строк с равномерным распределением
                Console.WriteLine("Generating 1,000,000 employees with uniform distribution...");
                var mainEmployees = GenerateEmployees(1000000, uniformDistribution: true);
                allEmployees.AddRange(mainEmployees);

                // 2. Генерация 100 строк с мужским полом и фамилией на "F"
                Console.WriteLine("Generating 100 male employees with last name starting with 'F'...");
                var fEmployees = GenerateMaleEmployeesWithF(100);
                allEmployees.AddRange(fEmployees);

                Console.WriteLine($"Total employees to save: {allEmployees.Count}");

                // Пакетная отправка в БД
                Employee.SaveBatchToDatabase(allEmployees, context, batchSize: 5000);

                Console.WriteLine("Data generation completed successfully!");
                Console.WriteLine($"Statistics:");
                Console.WriteLine($"   - Total employees: {allEmployees.Count}");
                Console.WriteLine($"   - Male employees with 'F' last name: {fEmployees.Count}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating test data: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
            }
        }
        // Генерация сотрудников с равномерным распределением
        private List<Employee> GenerateEmployees(int count, bool uniformDistribution = true)
        {
            var employees = new List<Employee>();
            var startDate = new DateOnly(1950, 1, 1);
            var endDate = new DateOnly(2005, 12, 31);
            var totalDays = endDate.DayNumber - startDate.DayNumber;

            for (int i = 0; i < count; i++)
            {
                // Равномерное распределение пола
                string gender = _random.Next(2) == 0 ? "Male" : "Female";

                // Генерация ФИО в зависимости от пола
                string firstName, lastName, middleName;

                if (gender == "Male")
                {
                    firstName = _maleFirstNames[_random.Next(_maleFirstNames.Length)];
                    lastName = _maleLastNames[_random.Next(_maleLastNames.Length)];
                    middleName = _maleMiddleNames[_random.Next(_maleMiddleNames.Length)];
                }
                else
                {
                    firstName = _femaleFirstNames[_random.Next(_femaleFirstNames.Length)];
                    lastName = _femaleLastNames[_random.Next(_femaleLastNames.Length)];
                    middleName = _femaleMiddleNames[_random.Next(_femaleMiddleNames.Length)];
                }

                string fullName = $"{lastName} {firstName} {middleName}";

                // Случайная дата рождения
                DateOnly dateOfBirth = startDate.AddDays(_random.Next(totalDays));

                employees.Add(new Employee(fullName, dateOfBirth, gender));

                // Прогресс для больших наборов
                if (count > 10000 && i % 10000 == 0)
                {
                    Console.WriteLine($"Generated {i}/{count} employees...");
                }
            }

            return employees;
        }
        // Генерация мужских сотрудников с фамилией на "F"
        private List<Employee> GenerateMaleEmployeesWithF(int count)
        {
            var employees = new List<Employee>();
            var startDate = new DateOnly(1970, 1, 1);
            var endDate = new DateOnly(2000, 12, 31);
            var totalDays = endDate.DayNumber - startDate.DayNumber;

            // Фамилии начинающиеся на "F"
            var fLastNames = new[] { "Fedorov", "Fomin", "Filatov", "Frolov", "Fadeev", "Filippov", "Firsov", "Fokin" };

            for (int i = 0; i < count; i++)
            {
                string firstName = _maleFirstNames[_random.Next(_maleFirstNames.Length)];
                string lastName = fLastNames[_random.Next(fLastNames.Length)];
                string middleName = _maleMiddleNames.Take(5).ElementAt(_random.Next(5)); // Мужские отчества

                string fullName = $"{lastName} {firstName} {middleName}";
                DateOnly dateOfBirth = startDate.AddDays(_random.Next(totalDays));

                employees.Add(new Employee(fullName, dateOfBirth, "Male"));
            }

            return employees;
        }
        public void GetMaleEmployeesWithFLastName()
        {
            try
            {
                using var context = new AppDbContext();

                Console.WriteLine("Querying male employees with last name starting with 'F'...");

                // Замер времени начала
                var startTime = DateTime.Now;

                // Выполняем запрос
                var employees = context.Employees
                    .Where(e => e.Gender == "Male" && e.FullName.StartsWith("F"))
                    .OrderBy(e => e.FullName)
                    .ToList();

                // Замер времени окончания
                var endTime = DateTime.Now;
                var executionTime = endTime - startTime;

                // Выводим результаты
                if (employees.Count == 0)
                {
                    Console.WriteLine("No male employees with last name starting with 'F' found.");
                    Console.WriteLine($"Query execution time: {executionTime.TotalMilliseconds} ms");
                    return;
                }

                Console.WriteLine($"Found {employees.Count} male employees with last name starting with 'F':");
                Console.WriteLine($"{"Full Name",-35} {"Date of Birth",-15} {"Age",-4}");
                Console.WriteLine(new string('-', 60));

                foreach (var employee in employees)
                {
                    Console.WriteLine($"{employee.FullName,-35} {employee.DateOfBirth,-15} {employee.CalculateAge(),-4}");
                }

                Console.WriteLine($"\nQuery statistics:");
                Console.WriteLine($"   - Total found: {employees.Count} employees");
                Console.WriteLine($"   - Execution time: {executionTime.TotalMilliseconds} ms");
                Console.WriteLine($"   - Started at: {startTime:HH:mm:ss.fff}");
                Console.WriteLine($"   - Ended at: {endTime:HH:mm:ss.fff}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing query: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
            }
        }
        private void CreatePartialIndexForSearch()
        {
            try
            {
                using var context = new AppDbContext();

                Console.WriteLine("Creating partial index");

                // Создаем частичный индекс
                var createIndexSql = @"
                     CREATE INDEX IF NOT EXISTS idx_partial_male_f 
                     ON ""Employees"" (""FullName"") 
                     WHERE ""Gender"" = 'Male' AND left(""FullName"", 1) = 'F'";

                context.Database.ExecuteSqlRaw(createIndexSql);
                Console.WriteLine("Partial index created: idx_partial_male_f");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not create partial index: {ex.Message}");
            }
        }

        public void SearchWithPartialIndex()
        {
            try
            {
                Console.WriteLine("Searching with PARTIAL INDEX...");

                //Создаем частичный индекс
                CreatePartialIndexForSearch();

                //Выполняем поиск с замером времени
                using var context = new AppDbContext();
                var stopwatch = Stopwatch.StartNew();

                var employees = context.Employees
                    .Where(e => e.Gender == "Male" && e.FullName.StartsWith("F"))
                    .OrderBy(e => e.FullName)
                    .AsNoTracking()
                    .ToList();

                stopwatch.Stop();

                

            
                if (employees.Count == 0)
                {
                    Console.WriteLine("No male employees with last name starting with 'F' found.");
                    return;
                }

                foreach (var employee in employees)
                {
                        Console.WriteLine($"{employee.FullName,-35} {employee.DateOfBirth,-15} {employee.CalculateAge(),-4}");
                }
                ShowIndexUsageInfo();
                //Выводим результаты
                Console.WriteLine($"Search completed in: {stopwatch.Elapsed.TotalMilliseconds:F2} ms");
                Console.WriteLine($"Found: {employees.Count} employees");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during search with partial index: {ex.Message}");
            }
        }
        private void ShowIndexUsageInfo()
        {
            try
            {
                using var context = new AppDbContext();

                // Проверяем, что индекс используется
                var explainSql = @"
                    EXPLAIN 
                    SELECT * FROM ""Employees"" 
                    WHERE ""Gender"" = 'Male' 
                    AND left(""FullName"", 1) = 'F'
                    LIMIT 1";

                var planLines = context.Database.SqlQueryRaw<string>(explainSql).ToList();

                Console.WriteLine($"\nQuery execution plan:");
                foreach (var line in planLines)
                {
                    if (line.Contains("Index Scan") && line.Contains("idx_partial_male_f"))
                    {
                        Console.WriteLine($"Index Scan using idx_partial_male_f");
                        break;
                    }
                    else if (line.Contains("Index Scan"))
                    {
                        Console.WriteLine($"{line.Trim()}");
                    }
                    else if (line.Contains("Seq Scan"))
                    {
                        Console.WriteLine($"Sequential Scan (index not used)");
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not get execution plan: {ex.Message}");
            }
        }

    }
}
