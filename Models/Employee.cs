using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public DateOnly DateOfBirth { get; set; }

    [Required]
    [MaxLength(10)]
    public string Gender { get; set; } = string.Empty;

    public Employee() { }

    public Employee(string fullName, DateOnly dateOfBirth, string gender)
    {
        FullName = fullName;
        DateOfBirth = dateOfBirth;
        Gender = gender;
    }

    // Метод для расчета возраста (полных лет)
    public int CalculateAge()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - DateOfBirth.Year;

        if (DateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    // Метод для отправки объекта в БД
    public void SaveToDatabase(AppDbContext context)
    {
        try
        {
            context.Employees.Add(this);
            context.SaveChanges();
        }
        catch (Exception ex)
        {
            Exception deepestException = ex;
            while (deepestException.InnerException != null)
            {
                deepestException = deepestException.InnerException;
            }

            throw new Exception($"Failed to save employee '{FullName}': {deepestException.Message}");
        }
    }

    // Статический метод для отправки нескольких объектов в БД
    public static void SaveRangeToDatabase(List<Employee> employees, AppDbContext context)
    {
        context.Employees.AddRange(employees);
        context.SaveChanges();
    }

    // Статический метод для пакетной отправки объектов в БД
    public static void SaveBatchToDatabase(List<Employee> employees, AppDbContext context, int batchSize = 1000)
    {
        try
        {
            Console.WriteLine($"Saving {employees.Count} employees in batches of {batchSize}...");

            for (int i = 0; i < employees.Count; i += batchSize)
            {
                var batch = employees.Skip(i).Take(batchSize).ToList();
                context.Employees.AddRange(batch);
                context.SaveChanges();

                // Очищаем контекст чтобы не накапливать объекты в памяти
                context.ChangeTracker.Clear();

                Console.WriteLine($"Saved batch {i / batchSize + 1}/{(employees.Count + batchSize - 1) / batchSize} ({Math.Min(i + batchSize, employees.Count)}/{employees.Count} employees)");
            }

            Console.WriteLine("All employees saved successfully!");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to save batch of employees: {ex.Message}", ex);
        }
    }
}