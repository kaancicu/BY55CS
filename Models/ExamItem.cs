namespace StudentTaskTracker.Models;

public class ExamItem : AcademicItem
{
    public string CourseName { get; set; }
    public DateTime ExamDate { get; set; }

    public ExamItem(string title, string courseName, DateTime examDate) : base(title)
    {
        CourseName = courseName;
        ExamDate = examDate;
    }

    public override string GetDetails()
    {
        return $"Exam: {Title} | Course: {CourseName} | Date: {ExamDate:yyyy-MM-dd}";
    }
}
