using System.Net.Mail;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using StudentProject.Interfaces;

namespace StudentProject.Models;

internal enum Curse
{
    Mathematics,
    ComputerScience,
    Physics,
    Literature,
    History
}

internal class Student : Human
{
  
    private string _studentNumber = string.Empty;
    private Curse _enrolledCurse;
    private DateTime _enrollmentDate;
    private int _rollNumber;
    private List<double> _grades = new();

    private static readonly Regex NameRegex =
        new(@"^[\p{L}][\p{L}\s\-']*$", RegexOptions.Compiled);

    private static readonly Regex StudentNumberRegex =
        new(@"^[A-Za-z0-9\-_]{2,20}$", RegexOptions.Compiled);

    // validaciebi da propebi
  


    
    public string StudentNumber
    {
        get => _studentNumber;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Student number cannot be empty.", nameof(StudentNumber));

            value = value.Trim();

            if (!StudentNumberRegex.IsMatch(value))
                throw new ArgumentException("Student number must be 2-20 characters (letters, digits, '-' or '_').", nameof(StudentNumber));

            _studentNumber = value;
        }
    }

    public Curse EnrolledCurse
    {
        get => _enrolledCurse;
        set
        {
            if (!Enum.IsDefined(typeof(Curse), value))
                throw new ArgumentException("Invalid course value.", nameof(EnrolledCurse));

            _enrolledCurse = value;
        }
    }

    public DateTime EnrollmentDate
    {
        get => _enrollmentDate;
        set
        {
            if (value.Date > DateTime.Today || value.Date < new DateTime(1950, 1, 1))
                throw new ArgumentOutOfRangeException(nameof(EnrollmentDate), "Invalid enrollment date.");

            _enrollmentDate = value.Date;
        }
    }

    public int RollNumber
    {
        get => _rollNumber;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(RollNumber), "Roll number must be a positive number.");

            _rollNumber = value;
        }
    }

 
    public List<double> Grades
    {
        get => _grades;
        set
        {
            if (value == null)
            {
                _grades = new List<double>();
                return;
            }

            if (value.Any(g => double.IsNaN(g) || double.IsInfinity(g) || g < 0.0 || g > 100.0))
                throw new ArgumentOutOfRangeException(nameof(Grades), "Each grade must be between 0 and 100.");

            _grades = value;
        }
    }

    [JsonIgnore]
    public double CalculatedGrade
    {
        get
        {
            if (Grades == null || Grades.Count == 0)
                return 0.0;

            return Grades.Average();
        }
    }

  
    public Student()
    {
        _enrollmentDate = DateTime.Today;
        _grades = new List<double>();
    }
    
    public Student(
        int id,
        string firstName,
        string lastName,
        DateTime birthDate,
        string studentNumber,
        Curse enrolledCurse,
        int rollNumber,
        List<double> grades)
        : this(id, firstName, lastName, birthDate, studentNumber, enrolledCurse, DateTime.Today, rollNumber, grades)
    {
    }

    // es json costructor magari
    [JsonConstructor]
    public Student(
        int id,
        string firstName,
        string lastName,
        DateTime birthDate,

        string studentNumber,
        Curse enrolledCurse,
        DateTime enrollmentDate,
        int rollNumber,
        List<double> grades)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
 
        StudentNumber = studentNumber;
        EnrolledCurse = enrolledCurse;
        EnrollmentDate = enrollmentDate == default ? DateTime.Today : enrollmentDate;
        RollNumber = rollNumber;
        Grades = grades ?? new List<double>();
    }

}