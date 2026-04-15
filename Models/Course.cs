namespace StudentTaskTracker.Models;

public class Course
{
    private string name = string.Empty;

    public int Id { get; set; }

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Course name cannot be empty.");
            name = value;
        }
    }

    public int Credit { get; set; }

    public Course(string name, int credit)
    {
        Name = name;
        Credit = credit;
    }
}
