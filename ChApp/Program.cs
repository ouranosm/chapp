using System.Globalization;
using ChApp;

var filePath = Path.Combine(AppContext.BaseDirectory, "employees.csv");

if (!File.Exists(filePath))
{
    Console.WriteLine($"File not found: {filePath}");
    return;
}

var lines = File.ReadAllLines(filePath);
var employees = new List<Employee>();

foreach (var line in lines.Skip(1))
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var parts = line.Split(',');

    employees.Add(new Employee
    {
        Id = int.TryParse(parts.ElementAtOrDefault(0), out var id) ? id : 0,
        FirstName = parts.ElementAtOrDefault(1)?.Trim() ?? string.Empty,
        LastName = parts.ElementAtOrDefault(2)?.Trim() ?? string.Empty,
        Email = parts.ElementAtOrDefault(3)?.Trim() ?? string.Empty,
        DateOfBirth = DateTime.TryParse(parts.ElementAtOrDefault(4)?.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dob)
            ? dob
            : DateTime.MinValue,
        Department = parts.ElementAtOrDefault(5)?.Trim() ?? string.Empty
    });
}

static (bool IsValid, string Reason) ValidateEmployee(Employee emp)
{
    var errors = new List<string>();

    if (string.IsNullOrWhiteSpace(emp.FirstName))
        errors.Add("Missing First Name");

    if (string.IsNullOrWhiteSpace(emp.LastName))
        errors.Add("Missing Last Name");

    if (string.IsNullOrWhiteSpace(emp.Email) || !emp.Email.Contains('@'))
        errors.Add("Invalid or Missing Email");

    var today = DateTime.Today;
    var age = today.Year - emp.DateOfBirth.Year;
    if (emp.DateOfBirth.Date > today.AddYears(-age))
        age--;

    if (age < 18)
        errors.Add($"Underage ({age})");

    return (errors.Count == 0, string.Join(", ", errors));
}

var validEmployees = employees
    .Where(e => ValidateEmployee(e).IsValid)
    .ToList();

var invalidEmployees = employees
    .Where(e => !ValidateEmployee(e).IsValid)
    .ToList();

Console.WriteLine("=== VALID EMPLOYEES ===");
foreach (var emp in validEmployees)
{
    Console.WriteLine($"Valid: {emp.FirstName} {emp.LastName} ({emp.Email}) - {emp.Department}");
}

Console.WriteLine("\n=== INVALID EMPLOYEES ===");
foreach (var emp in invalidEmployees)
{
    var (_, reason) = ValidateEmployee(emp);
    Console.WriteLine($"Invalid: {emp.FirstName} {emp.LastName} ({reason})");
}