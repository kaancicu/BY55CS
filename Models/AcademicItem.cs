namespace StudentTaskTracker.Models;

public abstract class AcademicItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public DateTime CreatedAt { get; set; }

    protected AcademicItem(string title)
    {
        Title = title;
        CreatedAt = DateTime.Now;
    }

    public abstract string GetDetails();
}
