namespace StudentProject.Interfaces;

internal interface IHuman
{
    int Id { get; set; }
    string FirstName { get; set; }
    string LastName { get; set; }
    DateTime BirthDate { get; }


    public int Age
    {
        get
        {
            var today = DateTime.Today;
            var age = today.Year - BirthDate.Year;

            if (BirthDate.Date > today.AddYears(-age))
            {
                age--;
            }
            return age;
        }
    }
}
