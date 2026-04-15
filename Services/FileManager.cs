using StudentTaskTracker.Models;

namespace StudentTaskTracker.Services;

public class FileManager
{
    public List<TaskItem> ImportTasksFromFile(string filePath)
    {
        List<TaskItem> tasks = new();

        if (!File.Exists(filePath))
            throw new FileNotFoundException("The selected file could not be found.");

        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split('|');
            if (parts.Length != 5)
                continue;

            TaskItem task = new(
                parts[0],
                parts[1],
                Enum.Parse<PriorityLevel>(parts[2]),
                DateTime.Parse(parts[3]));

            task.IsCompleted = bool.Parse(parts[4]);
            tasks.Add(task);
        }

        return tasks;
    }

    public void ExportTasksToFile(string filePath, List<TaskItem> tasks)
    {
        using StreamWriter writer = new(filePath, false);
        foreach (TaskItem task in tasks)
        {
            writer.WriteLine(task.ExportText());
        }
    }
}
