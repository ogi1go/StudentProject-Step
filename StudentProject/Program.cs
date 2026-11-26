using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using StudentProject.Interfaces;
using StudentProject.Models;
using StudentProject.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var studentService = new StudentService("students.json");

while (true)
{
    Console.Clear();
    Console.WriteLine("==========================================");
    Console.WriteLine("          STUDENT MANAGEMENT SYSTEM       ");
    Console.WriteLine("==========================================");
    Console.WriteLine("1. Add a new student");
    Console.WriteLine("2. View all students");
    Console.WriteLine("3. Find student by list number");
    Console.WriteLine("4. Find student by student number");
    Console.WriteLine("5. View selected student's grades");
    Console.WriteLine("6. Add or update student's grade");
    Console.WriteLine("7. Delete student");
    Console.WriteLine("0. Exit");
    Console.WriteLine("==========================================");
    Console.Write("Select an option: ");

    string? choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            AddNewStudent(studentService);
            break;
        case "2":
            ShowAllStudents(studentService);
            break;
        case "3":
            FindStudentByListIndex(studentService);
            break;
        case "4":
            FindStudentByNumber(studentService);
            break;
        case "5":
            ViewStudentGrades(studentService);
            break;
        case "6":
            ManageStudentGrades(studentService);
            break;
        case "7":
            DeleteStudent(studentService);
            break;
        case "0":
            Console.WriteLine("Exiting program...");
            return;
        default:
            Console.WriteLine("Invalid option. Please enter a number from 0 to 7.");
            break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey(true);
}

static void AddNewStudent(StudentService service)
{
    Console.WriteLine("--- Add New Student ---");

    int id = ReadPositiveInt("Student ID: ", val =>
        service.IsIdTaken(val) ? $"ID {val} is already taken. Enter another ID." : null);

    string firstName = ReadName("First name: ");
    string lastName = ReadName("Last name: ");
    DateTime birthDate = ReadBirthDate("Birth date (YYYY-MM-DD): ");
    string email = ReadEmail("Email: ");
    string password = ReadPassword("Password (min 4 chars, no spaces): ");

    string studentNumber = ReadValidatedString("Student number (e.g. ST-101): ", raw =>
    {
        if (!Regex.IsMatch(raw, @"^[A-Za-z0-9\-_]{2,20}$"))
            return "Student number must be 2–20 characters (letters, digits, '-' or '_').";
        if (service.IsStudentNumberTaken(raw))
            return $"Student number '{raw}' already exists.";
        return null;
    });

    Curse curse = ReadCurse();
    int rollNumber = ReadPositiveInt("Roll number: ");
    double gpa = ReadDoubleInRange("GPA (0.0 - 4.0): ", 0.0, 4.0);

    var grades = new List<double>();
    double initialGrade = ReadDoubleInRange("Initial grade (0 - 100, or -1 to skip): ", -1.0, 100.0);
    if (initialGrade >= 0)
    {
        grades.Add(initialGrade);
    }

    var student = new Student(
        id: id,
        firstName: firstName,
        lastName: lastName,
        birthDate: birthDate,
        email: email,
        password: password,
        studentNumber: studentNumber,
        enrolledCurse: curse,
        gpa: gpa,
        rollNumber: rollNumber,
        grades: grades
    );

    var (success, error) = service.AddStudent(student);
    Console.WriteLine(success
        ? "Student added and saved to students.json."
        : $"Validation error: {error}");
}

static void ShowAllStudents(StudentService service)
{
    var students = service.GetAllStudents();
    Console.WriteLine($"--- All Students (Total: {students.Count}) ---\n");

    if (students.Count == 0)
    {
        Console.WriteLine("No students found.");
        return;
    }

    Console.WriteLine($"{"#",-4} {"ID",-5} {"Full Name",-24} {"Number",-12} {"Course",-16} {"GPA",-6} {"Average",-8} {"Grades"}");
    Console.WriteLine(new string('-', 95));

    for (int i = 0; i < students.Count; i++)
    {
        var s = students[i];
        string fullName = $"{s.FirstName} {s.LastName}";
        if (fullName.Length > 23) fullName = fullName[..20] + "...";

        string gradesStr = s.Grades.Count > 0
            ? string.Join(", ", s.Grades.Select(g => g.ToString("0.##", CultureInfo.InvariantCulture)))
            : "none";

        Console.WriteLine(
            $"{i + 1,-4} " +
            $"{s.Id,-5} " +
            $"{fullName,-24} " +
            $"{s.StudentNumber,-12} " +
            $"{s.EnrolledCurse,-16} " +
            $"{s.GPA,-6:0.##} " +
            $"{s.CalculatedGrade,-8:0.##} " +
            $"{gradesStr}"
        );
    }
}

static void FindStudentByListIndex(StudentService service)
{
    var students = service.GetAllStudents();
    if (students.Count == 0)
    {
        Console.WriteLine("No students found.");
        return;
    }

    Console.WriteLine("--- Find Student by List Number ---");
    int index = ReadIntInRange($"Enter list number (1..{students.Count}): ", 1, students.Count);
    PrintStudentDetails(index, students[index - 1]);
}

static void FindStudentByNumber(StudentService service)
{
    var students = service.GetAllStudents();
    if (students.Count == 0)
    {
        Console.WriteLine("No students found.");
        return;
    }

    Console.WriteLine("--- Find Student by Student Number ---");
    string studentNumber = ReadValidatedString("Enter student number: ", raw =>
        string.IsNullOrWhiteSpace(raw) ? "Student number cannot be empty." : null);

    var student = service.GetByStudentNumber(studentNumber);
    if (student == null)
    {
        Console.WriteLine($"No student found with number '{studentNumber}'.");
        return;
    }

    int listIndex = -1;
    for (int i = 0; i < students.Count; i++)
    {
        if (students[i].Id == student.Id)
        {
            listIndex = i + 1;
            break;
        }
    }

    PrintStudentDetails(listIndex, student);
}

static void ViewStudentGrades(StudentService service)
{
    var student = PickStudentByListIndex(service, "View Student Grades");
    if (student == null) return;

    Console.WriteLine($"\nGrades for {student.FirstName} {student.LastName} (ID: {student.Id}):");
    if (student.Grades.Count == 0)
    {
        Console.WriteLine("No grades recorded yet.");
        return;
    }

    for (int i = 0; i < student.Grades.Count; i++)
    {
        Console.WriteLine($"  [{i + 1}] {student.Grades[i].ToString("0.##", CultureInfo.InvariantCulture)}");
    }
    Console.WriteLine($"Average grade: {student.CalculatedGrade:0.##}");
}

static void ManageStudentGrades(StudentService service)
{
    var student = PickStudentByListIndex(service, "Manage Student Grades");
    if (student == null) return;

    Console.WriteLine($"\nStudent: {student.FirstName} {student.LastName}");
    Console.WriteLine("Current grades: " + (student.Grades.Count > 0
        ? string.Join(", ", student.Grades.Select((g, idx) => $"#{idx + 1}: {g:0.##}"))
        : "none"));

    Console.WriteLine("\n1. Add a new grade");
    Console.WriteLine("2. Update an existing grade by number");
    Console.WriteLine("0. Cancel");
    Console.Write("Select an action: ");
    string? action = Console.ReadLine()?.Trim();

    if (action == "1")
    {
        double newGrade = ReadDoubleInRange("Enter new grade (0 - 100): ", 0.0, 100.0);
        if (service.AddGradeToStudent(student.Id, newGrade))
        {
            Console.WriteLine("Grade added and saved to students.json.");
        }
        else
        {
            Console.WriteLine("Failed to add grade.");
        }
    }
    else if (action == "2")
    {
        if (student.Grades.Count == 0)
        {
            Console.WriteLine("This student has no grades to update.");
            return;
        }

        int gradeNum = ReadIntInRange($"Enter grade number to update (1..{student.Grades.Count}): ", 1, student.Grades.Count);
        double updatedGrade = ReadDoubleInRange("Enter new grade value (0 - 100): ", 0.0, 100.0);

        if (service.UpdateStudentGrade(student.Id, gradeNum - 1, updatedGrade))
        {
            Console.WriteLine("Grade updated and saved to students.json.");
        }
        else
        {
            Console.WriteLine("Failed to update grade.");
        }
    }
    else
    {
        Console.WriteLine("Cancelled.");
    }
}

static void DeleteStudent(StudentService service)
{
    var student = PickStudentByListIndex(service, "Delete Student");
    if (student == null) return;

    while (true)
    {
        Console.Write($"Are you sure you want to delete {student.FirstName} {student.LastName} (ID: {student.Id})? (y/n): ");
        string? confirm = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (confirm is "y" or "yes")
        {
            if (service.RemoveStudentById(student.Id))
                Console.WriteLine("Student deleted and students.json updated.");
            return;
        }

        if (confirm is "n" or "no")
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }

        Console.WriteLine("Please enter 'y' or 'n'.");
    }
}

static Student? PickStudentByListIndex(StudentService service, string title)
{
    var students = service.GetAllStudents();
    Console.WriteLine($"--- {title} ---");

    if (students.Count == 0)
    {
        Console.WriteLine("No students found.");
        return null;
    }

    for (int i = 0; i < students.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {students[i].FirstName} {students[i].LastName} (ID: {students[i].Id}, #{students[i].StudentNumber})");
    }

    int index = ReadIntInRange($"\nSelect student list number (1..{students.Count}): ", 1, students.Count);
    return students[index - 1];
}

static void PrintStudentDetails(int listIndex, Student s)
{
    Console.WriteLine("\n--- Student Details ---");
    if (listIndex > 0)
    {
        Console.WriteLine($"List Number     : {listIndex}");
    }
    Console.WriteLine($"ID              : {s.Id}");
    Console.WriteLine($"Name            : {s.FirstName} {s.LastName}");
    Console.WriteLine($"Birth Date      : {s.BirthDate:yyyy-MM-dd} (Age: {((IHuman)s).Age})");
    Console.WriteLine($"Email           : {s.Email}");
    Console.WriteLine($"Student Number  : {s.StudentNumber}");
    Console.WriteLine($"Course          : {s.EnrolledCurse}");
    Console.WriteLine($"Roll Number     : {s.RollNumber}");
    Console.WriteLine($"Enrollment Date : {s.EnrollmentDate:yyyy-MM-dd}");
    Console.WriteLine($"GPA             : {s.GPA:0.##}");
    Console.WriteLine($"Average Grade   : {s.CalculatedGrade:0.##}");
    Console.WriteLine("Grades          : " + (s.Grades.Count > 0
        ? string.Join(", ", s.Grades.Select(g => g.ToString("0.##", CultureInfo.InvariantCulture)))
        : "no grades"));
}

static Curse ReadCurse()
{
    var values = Enum.GetValues<Curse>();
    Console.WriteLine("Select course:");
    for (int i = 0; i < values.Length; i++)
    {
        Console.WriteLine($"  {i + 1}. {values[i]}");
    }

    int choice = ReadIntInRange($"Course number (1..{values.Length}): ", 1, values.Length);
    return values[choice - 1];
}

// --- Validation Helpers ---

static string ReadValidatedString(string prompt, Func<string, string?> validator)
{
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        string? error = validator(input);
        if (error == null)
            return input;

        Console.WriteLine($"[Invalid input] {error}");
    }
}

static string ReadName(string prompt) =>
    ReadValidatedString(prompt, raw =>
    {
        if (raw.Length < 2 || raw.Length > 50)
            return "Name must be between 2 and 50 characters.";
        if (!Regex.IsMatch(raw, @"^[\p{L}\-'\s]+$"))
            return "Name can only contain letters, spaces, hyphens, or apostrophes.";
        return null;
    });

static string ReadEmail(string prompt) =>
    ReadValidatedString(prompt, raw =>
        StudentService.IsValidEmail(raw) ? null : "Please enter a valid email (e.g. name@example.com).");

static string ReadPassword(string prompt) =>
    ReadValidatedString(prompt, raw =>
    {
        if (raw.Length < 4 || raw.Length > 64)
            return "Password must be between 4 and 64 characters.";
        if (raw.Contains(' '))
            return "Password cannot contain spaces.";
        return null;
    });

static int ReadPositiveInt(string prompt, Func<int, string?>? extraRule = null)
{
    while (true)
    {
        Console.Write(prompt);
        if (!int.TryParse(Console.ReadLine()?.Trim(), out int value) || value <= 0)
        {
            Console.WriteLine("[Invalid input] Please enter a positive integer (> 0).");
            continue;
        }

        string? error = extraRule?.Invoke(value);
        if (error == null)
            return value;

        Console.WriteLine($"[Invalid input] {error}");
    }
}

static int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine()?.Trim(), out int value) && value >= min && value <= max)
            return value;

        Console.WriteLine($"[Invalid input] Please enter an integer between {min} and {max}.");
    }
}

static double ReadDoubleInRange(string prompt, double min, double max)
{
    while (true)
    {
        Console.Write(prompt);
        string? raw = Console.ReadLine()?.Trim().Replace(',', '.');
        if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) &&
            !double.IsNaN(value) && !double.IsInfinity(value) &&
            value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine($"[Invalid input] Please enter a number between {min} and {max}.");
    }
}

static DateTime ReadBirthDate(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? raw = Console.ReadLine()?.Trim();
        if (!DateTime.TryParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            Console.WriteLine("[Invalid input] Use YYYY-MM-DD format (e.g. 2006-09-15).");
            continue;
        }

        var minDate = new DateTime(1920, 1, 1);
        var maxDate = DateTime.Today.AddYears(-14); // Minimum realistic student age: 14
        if (date < minDate || date > maxDate)
        {
            Console.WriteLine($"[Invalid input] Date must be between {minDate:yyyy-MM-dd} and {maxDate:yyyy-MM-dd}.");
            continue;
        }

        return date;
    }
}