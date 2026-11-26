using System.Text.RegularExpressions;
using StudentProject.Models;

namespace StudentProject.Services;

internal class StudentService
{
    private readonly string _filePath;
    private readonly JsonFileUtils _fileUtils;
    private readonly List<Student> _students;

    public StudentService(string filePath = "students.json")
    {
        _filePath = filePath;
        _fileUtils = new JsonFileUtils();
        _students = _fileUtils.Read<List<Student>>(_filePath) ?? new List<Student>();
    }
    //aseivebs fileshi
    private void SaveChanges()
    {
        _fileUtils.Write(_filePath, _students);
    }

    public bool IsIdTaken(int id) => _students.Any(s => s.Id == id);

    public bool IsStudentNumberTaken(string studentNumber) =>
        !string.IsNullOrWhiteSpace(studentNumber) &&
        _students.Any(s => s.StudentNumber.Equals(studentNumber.Trim(), StringComparison.OrdinalIgnoreCase));
    //strudentebis damateba
    public (bool Success, string ErrorMessage) AddStudent(Student student)
    {
        if (student == null)
            return (false, "Student object cannot be null.");

        if (student.Id <= 0)
            return (false, "Student ID must be a positive number.");

        if (IsIdTaken(student.Id))
            return (false, $"A student with ID {student.Id} already exists.");

        if (string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName))
            return (false, "First name and last name are required.");

        if (!IsValidEmail(student.Email))
            return (false, "Invalid email format.");

        if (string.IsNullOrWhiteSpace(student.Password) || student.Password.Length < 4)
            return (false, "Password must be at least 4 characters long.");

        if (string.IsNullOrWhiteSpace(student.StudentNumber))
            return (false, "Student number is required.");

        if (IsStudentNumberTaken(student.StudentNumber))
            return (false, $"Student number '{student.StudentNumber}' is already in use.");

        if (student.RollNumber <= 0)
            return (false, "Roll number must be a positive number.");

        if (student.GPA < 0.0 || student.GPA > 4.0)
            return (false, "GPA must be between 0.0 and 4.0.");

        if (student.BirthDate > DateTime.Today || student.BirthDate < new DateTime(1920, 1, 1))
            return (false, "Birth date is out of valid range.");

        if (student.Grades.Any(g => g < 0.0 || g > 100.0))
            return (false, "Grades must be between 0 and 100.");

        _students.Add(student);
        SaveChanges();
        return (true, string.Empty);
    }
    //shlis
    public bool RemoveStudentById(int studentId)
    {
        var student = _students.FirstOrDefault(s => s.Id == studentId);
        if (student == null)
            return false;

        _students.Remove(student);
        SaveChanges();
        return true;
    }
    //igebs
    public Student? GetByStudentNumber(string studentNumber)
    {
        if (string.IsNullOrWhiteSpace(studentNumber))
            return null;

        return _students.FirstOrDefault(s =>
            s.StudentNumber.Equals(studentNumber.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public bool AddGradeToStudent(int studentId, double grade)
    {
        if (grade < 0.0 || grade > 100.0)
            return false;

        var student = _students.FirstOrDefault(s => s.Id == studentId);
        if (student == null)
            return false;

        student.Grades.Add(grade);
        SaveChanges();
        return true;
    }

    public bool AddGradeToStudent(string studentNumber, double grade)
    {
        if (grade < 0.0 || grade > 100.0)
            return false;

        var student = GetByStudentNumber(studentNumber);
        if (student == null)
            return false;

        student.Grades.Add(grade);
        SaveChanges();
        return true;
    }

    public bool UpdateStudentGrade(int studentId, int gradeIndex, double newGrade)
    {
        if (newGrade < 0.0 || newGrade > 100.0)
            return false;

        var student = _students.FirstOrDefault(s => s.Id == studentId);
        if (student != null && gradeIndex >= 0 && gradeIndex < student.Grades.Count)
        {
            student.Grades[gradeIndex] = newGrade;
            SaveChanges();
            return true;
        }

        return false;
    }

    public IReadOnlyList<Student> GetAllStudents()
    {
        return _students.AsReadOnly();
    }

    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}