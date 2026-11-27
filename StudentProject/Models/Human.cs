using System.Text.RegularExpressions;
using StudentProject.Interfaces;

namespace StudentProject.Models;

internal abstract class Human : IHuman
{
    private int _id;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private DateOnly _birthDate;

    private static readonly Regex NameRegex =
        new(@"^[\p{L}][\p{L}\s\-']*$", RegexOptions.Compiled);

    protected Human()
    {
        _birthDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-18));
    }

    public int Id
    {
        get => _id;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Id), "ID must be a positive number.");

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

    public DateOnly BirthDate
    {
        get => _birthDate;
        set
        {
            var minDate = new DateOnly(1920, 1, 1);
            var maxDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-14));

            if (value < minDate || value > maxDate)
                throw new ArgumentOutOfRangeException(
                    nameof(BirthDate),
                    $"Birth date must be between {minDate:yyyy-MM-dd} and {maxDate:yyyy-MM-dd}.");

            _birthDate = value;
        }
    }
}