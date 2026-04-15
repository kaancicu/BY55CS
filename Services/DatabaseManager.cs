using Microsoft.Data.Sqlite;
using StudentTaskTracker.Models;

namespace StudentTaskTracker.Services;

public class DatabaseManager
{
    private readonly string connectionString = "Data Source=studenttasks.db";

    public void InitializeDatabase()
    {
        using SqliteConnection connection = new(connectionString);
        connection.Open();

        string taskTable = @"
            CREATE TABLE IF NOT EXISTS Tasks(
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Description TEXT NOT NULL,
                Priority TEXT NOT NULL,
                Deadline TEXT NOT NULL,
                IsCompleted INTEGER NOT NULL,
                CreatedAt TEXT NOT NULL
            );";

        string courseTable = @"
            CREATE TABLE IF NOT EXISTS Courses(
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Credit INTEGER NOT NULL
            );";

        using SqliteCommand command = new(taskTable, connection);
        command.ExecuteNonQuery();
        command.CommandText = courseTable;
        command.ExecuteNonQuery();
    }

    public void AddTask(TaskItem task)
    {
        using SqliteConnection connection = new(connectionString);
        connection.Open();

        string query = @"INSERT INTO Tasks(Title, Description, Priority, Deadline, IsCompleted, CreatedAt)
                         VALUES(@Title, @Description, @Priority, @Deadline, @IsCompleted, @CreatedAt)";

        using SqliteCommand command = new(query, connection);
        command.Parameters.AddWithValue("@Title", task.Title);
        command.Parameters.AddWithValue("@Description", task.Description);
        command.Parameters.AddWithValue("@Priority", task.Priority.ToString());
        command.Parameters.AddWithValue("@Deadline", task.Deadline.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@IsCompleted", task.IsCompleted ? 1 : 0);
        command.Parameters.AddWithValue("@CreatedAt", task.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
        command.ExecuteNonQuery();
    }

    public void UpdateTask(TaskItem task)
    {
        using SqliteConnection connection = new(connectionString);
        connection.Open();

        string query = @"UPDATE Tasks
                         SET Title=@Title, Description=@Description, Priority=@Priority, Deadline=@Deadline, IsCompleted=@IsCompleted
                         WHERE Id=@Id";

        using SqliteCommand command = new(query, connection);
        command.Parameters.AddWithValue("@Title", task.Title);
        command.Parameters.AddWithValue("@Description", task.Description);
        command.Parameters.AddWithValue("@Priority", task.Priority.ToString());
        command.Parameters.AddWithValue("@Deadline", task.Deadline.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@IsCompleted", task.IsCompleted ? 1 : 0);
        command.Parameters.AddWithValue("@Id", task.Id);
        command.ExecuteNonQuery();
    }

    public List<TaskItem> GetAllTasks()
    {
        List<TaskItem> tasks = new();

        using SqliteConnection connection = new(connectionString);
        connection.Open();

        string query = "SELECT * FROM Tasks ORDER BY Deadline ASC";
        using SqliteCommand command = new(query, connection);
        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            TaskItem task = new(
                reader["Title"].ToString() ?? string.Empty,
                reader["Description"].ToString() ?? string.Empty,
                Enum.Parse<PriorityLevel>(reader["Priority"].ToString() ?? "Low"),
                DateTime.Parse(reader["Deadline"].ToString() ?? DateTime.Today.ToString("yyyy-MM-dd"))
            )
            {
                Id = Convert.ToInt32(reader["Id"]),
                IsCompleted = Convert.ToInt32(reader["IsCompleted"]) == 1,
                CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString() ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            };

            tasks.Add(task);
        }

        return tasks;
    }

    public void DeleteTask(int id)
    {
        using SqliteConnection connection = new(connectionString);
        connection.Open();

        string query = "DELETE FROM Tasks WHERE Id=@Id";
        using SqliteCommand command = new(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public void AddCourse(Course course)
    {
        using SqliteConnection connection = new(connectionString);
        connection.Open();

        string query = "INSERT INTO Courses(Name, Credit) VALUES(@Name, @Credit)";
        using SqliteCommand command = new(query, connection);
        command.Parameters.AddWithValue("@Name", course.Name);
        command.Parameters.AddWithValue("@Credit", course.Credit);
        command.ExecuteNonQuery();
    }

    public List<Course> GetAllCourses()
    {
        List<Course> courses = new();

        using SqliteConnection connection = new(connectionString);
        connection.Open();

        string query = "SELECT * FROM Courses ORDER BY Name ASC";
        using SqliteCommand command = new(query, connection);
        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            Course course = new(reader["Name"].ToString() ?? string.Empty, Convert.ToInt32(reader["Credit"]))
            {
                Id = Convert.ToInt32(reader["Id"])
            };
            courses.Add(course);
        }

        return courses;
    }
}
