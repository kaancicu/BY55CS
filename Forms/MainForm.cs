using StudentTaskTracker.Models;
using StudentTaskTracker.Services;

namespace StudentTaskTracker.Forms;

public partial class MainForm : Form
{
    private readonly DatabaseManager dbManager = new();
    private readonly FileManager fileManager = new();
    private readonly TaskNotifier notifier = new();

    public MainForm()
    {
        InitializeComponent();
        dbManager.InitializeDatabase();
        notifier.OnTaskChanged += ShowStatus;
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        lblStatus.Text = "Ready.";
    }

    private void ShowStatus(string message)
    {
        lblStatus.Text = message;
    }

    private async void btnLoadTasks_Click(object sender, EventArgs e)
    {
        await RefreshTasksAsync();
    }

    private async Task RefreshTasksAsync()
    {
        try
        {
            btnLoadTasks.Enabled = false;
            lblStatus.Text = "Loading tasks...";

            List<TaskItem> tasks = await Task.Run(() =>
            {
                Thread.Sleep(700);
                return dbManager.GetAllTasks();
            });

            dgvTasks.DataSource = null;
            dgvTasks.AutoGenerateColumns = true;
            dgvTasks.DataSource = tasks;

            if (dgvTasks.Columns["CreatedAt"] != null)
                dgvTasks.Columns["CreatedAt"].Visible = false;
            if (dgvTasks.Columns["Description"] != null)
                dgvTasks.Columns["Description"].Width = 220;

            ShowHighPriority(tasks);
            lblStatus.Text = $"{tasks.Count} task(s) loaded.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnLoadTasks.Enabled = true;
        }
    }

    private void ShowHighPriority(List<TaskItem> tasks)
    {
        flowHighPriority.Controls.Clear();

        foreach (TaskItem task in tasks.Where(t => t.Priority == PriorityLevel.High && !t.IsCompleted))
        {
            Label lbl = new();
            lbl.AutoSize = true;
            lbl.BorderStyle = BorderStyle.FixedSingle;
            lbl.Padding = new Padding(8);
            lbl.Margin = new Padding(5);
            lbl.Text = task.Title + " - " + task.Deadline.ToShortDateString();
            flowHighPriority.Controls.Add(lbl);
        }
    }

    private TaskItem? GetSelectedTask()
    {
        if (dgvTasks.CurrentRow?.DataBoundItem is TaskItem task)
            return task;

        return null;
    }

    private async void btnAddTask_Click(object sender, EventArgs e)
    {
        using TaskForm form = new(dbManager, notifier);
        if (form.ShowDialog() == DialogResult.OK)
            await RefreshTasksAsync();
    }

    private async void btnEditTask_Click(object sender, EventArgs e)
    {
        TaskItem? selectedTask = GetSelectedTask();
        if (selectedTask == null)
        {
            MessageBox.Show("Please select a task first.");
            return;
        }

        using TaskForm form = new(dbManager, notifier, selectedTask);
        if (form.ShowDialog() == DialogResult.OK)
            await RefreshTasksAsync();
    }

    private async void btnDeleteTask_Click(object sender, EventArgs e)
    {
        TaskItem? selectedTask = GetSelectedTask();
        if (selectedTask == null)
        {
            MessageBox.Show("Please select a task first.");
            return;
        }

        DialogResult result = MessageBox.Show(
            "Delete selected task?",
            "Confirm",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        dbManager.DeleteTask(selectedTask.Id);
        notifier.Notify("Task deleted: " + selectedTask.Title);
        await RefreshTasksAsync();
    }

    private async void btnImport_Click(object sender, EventArgs e)
    {
        using OpenFileDialog dialog = new();
        dialog.Filter = "Text files|*.txt";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            List<TaskItem> tasks = fileManager.ImportTasksFromFile(dialog.FileName);
            foreach (TaskItem task in tasks)
            {
                dbManager.AddTask(task);
            }

            notifier.Notify($"Imported {tasks.Count} task(s).");
            await RefreshTasksAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Import Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnExport_Click(object sender, EventArgs e)
    {
        using SaveFileDialog dialog = new();
        dialog.Filter = "Text files|*.txt";
        dialog.FileName = "exported_tasks.txt";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            List<TaskItem> tasks = dbManager.GetAllTasks();
            fileManager.ExportTasksToFile(dialog.FileName, tasks);
            notifier.Notify("Tasks exported.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAddCourse_Click(object sender, EventArgs e)
    {
        using CourseForm form = new(dbManager);
        form.ShowDialog();
    }
}
