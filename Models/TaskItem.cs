using StudentTaskTracker.Interfaces;

namespace StudentTaskTracker.Models;

public class TaskItem : AcademicItem, IExportable
{
    private string description = string.Empty;

    public string Description
    {
        get => description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Description cannot be empty.");
            description = value;
        }
    }

    public PriorityLevel Priority { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime Deadline { get; set; }

    public TaskItem(string title, string description, PriorityLevel priority, DateTime deadline) : base(title)
    {
        Description = description;
        Priority = priority;
        Deadline = deadline;
    }

    public override string GetDetails()
    {
        return $"Task: {Title} | Priority: {Priority} | Deadline: {Deadline:yyyy-MM-dd} | Completed: {IsCompleted}";
    }

    public string ExportText()
    {
        return $"{Title}|{Description}|{Priority}|{Deadline:yyyy-MM-dd}|{IsCompleted}";
    }
}
