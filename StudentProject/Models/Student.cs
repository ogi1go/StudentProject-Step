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

internal class Student : IHuman
{
    private int _id;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private DateTime _birthDate;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _studentNumber = string.Empty;
    private Curse _enrolledCurse;
    private DateTime _enrollmentDate;
    private int _rollNumber;
    private double _gpa;
    private List<double> _grades = new();

    private static readonly Regex NameRegex =
        new(@"^[\p{L}][\p{L}\s\-']*$", RegexOptions.Compiled);

    private static readonly Regex StudentNumberRegex =
        new(@"^[A-Za-z0-9\-_]{2,20}$", RegexOptions.Compiled);

    // validaciebi da propebi
    public int Id
    {
        get => _id;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Id), "Student ID must be a positive number.");

            _id = value;
        }
    }

    public string FirstName
    {
        get => _firstName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("First name cannot be empty.", nameof(FirstName));

            value = value.Trim();

            if (value.Length < 2 || value.Length > 50)
                throw new ArgumentException("First name must be between 2 and 50 characters.", nameof(FirstName));

            if (!NameRegex.IsMatch(value))
                throw new ArgumentException("Invalid first name format.", nameof(FirstName));

            _firstName = value;
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Last name cannot be empty.", nameof(LastName));

            value = value.Trim();

            if (value.Length < 2 || value.Length > 50)
                throw new ArgumentException("Last name must be between 2 and 50 characters.", nameof(LastName));

            if (!NameRegex.IsMatch(value))
                throw new ArgumentException("Invalid last name format.", nameof(LastName));

            _lastName = value;
        }
    }

    public DateTime BirthDate
    {
        get => _birthDate;
        set
        {
            var minDate = new DateTime(1920, 1, 1);
            var maxDate = DateTime.Today.AddYears(-14);

            if (value.Date < minDate || value.Date > maxDate)
                throw new ArgumentOutOfRangeException(
                    nameof(BirthDate),
                    $"Birth date must be between {minDate:yyyy-MM-dd} and {maxDate:yyyy-MM-dd}.");

            _birthDate = value.Date;
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email cannot be empty.", nameof(Email));

            value = value.Trim();

            if (value.Length > 254 || !IsValidEmail(value))
                throw new ArgumentException("Invalid email.", nameof(Email));

            _email = value.ToLowerInvariant();
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Password cannot be empty.", nameof(Password));

            if (value.Length < 4 || value.Length > 64)
                throw new ArgumentException("Password must be between 4 and 64 characters.", nameof(Password));

            if (value.Contains(' '))
                throw new ArgumentException("Password cannot contain spaces.", nameof(Password));

            _password = value;
        }
    }

    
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

    public double GPA
    {
        get => _gpa;
        set
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0.0 || value > 4.0)
                throw new ArgumentOutOfRangeException(nameof(GPA), "GPA must be between 0.0 and 4.0.");

            _gpa = value;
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

    // Parameterless constructor (kept for compatibility, avoids failing default BirthDate validation)
    public Student()
    {
        _enrollmentDate = DateTime.Today;
        _birthDate = DateTime.Today.AddYears(-18);
        _grades = new List<double>();
    }
    
    public Student(
        int id,
        string firstName,
        string lastName,
        DateTime birthDate,
        string email,
        string password,
        string studentNumber,
        Curse enrolledCurse,
        double gpa,
        int rollNumber,
        List<double> grades)
        : this(id, firstName, lastName, birthDate, email, password, studentNumber, enrolledCurse, DateTime.Today, gpa, rollNumber, grades)
    {
    }

    // es json costructor magari
    [JsonConstructor]
    public Student(
        int id,
        string firstName,
        string lastName,
        DateTime birthDate,
        string email,
        string password,
        string studentNumber,
        Curse enrolledCurse,
        DateTime enrollmentDate,
        double gpa,
        int rollNumber,
        List<double> grades)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        Email = email;
        Password = password;
        StudentNumber = studentNumber;
        EnrolledCurse = enrolledCurse;
        EnrollmentDate = enrollmentDate == default ? DateTime.Today : enrollmentDate;
        GPA = gpa;
        RollNumber = rollNumber;
        Grades = grades ?? new List<double>();
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);

            return address.Address == email
                   && email.Contains('.', StringComparison.Ordinal)
                   && email.IndexOf('@') < email.LastIndexOf('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}