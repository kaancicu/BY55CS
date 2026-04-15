using StudentTaskTracker.Exceptions;
using StudentTaskTracker.Models;
using StudentTaskTracker.Services;

namespace StudentTaskTracker.Forms;

public partial class TaskForm : Form
{
    private readonly DatabaseManager dbManager;
    private readonly TaskNotifier notifier;
    private readonly TaskItem? editingTask;

    public TaskForm(DatabaseManager manager, TaskNotifier taskNotifier)
    {
        InitializeComponent();
        dbManager = manager;
        notifier = taskNotifier;
        cmbPriority.DataSource = Enum.GetValues(typeof(PriorityLevel));
        Text = "Add Task";
        btnSave.Text = "Save";
        dtpDeadline.Value = DateTime.Today.AddDays(1);
    }

    public TaskForm(DatabaseManager manager, TaskNotifier taskNotifier, TaskItem taskToEdit)
    {
        InitializeComponent();
        dbManager = manager;
        notifier = taskNotifier;
        editingTask = taskToEdit;
        cmbPriority.DataSource = Enum.GetValues(typeof(PriorityLevel));

        Text = "Edit Task";
        btnSave.Text = "Update";

        txtTitle.Text = editingTask.Title;
        txtDescription.Text = editingTask.Description;
        cmbPriority.SelectedItem = editingTask.Priority;
        dtpDeadline.Value = editingTask.Deadline;
        chkCompleted.Checked = editingTask.IsCompleted;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
                throw new InvalidTaskDataException("Title cannot be empty.");

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
                throw new InvalidTaskDataException("Description cannot be empty.");

            if (dtpDeadline.Value.Date < DateTime.Today)
                throw new InvalidTaskDataException("Deadline cannot be in the past.");

            if (editingTask == null)
            {
                TaskItem task = new(
                    txtTitle.Text.Trim(),
                    txtDescription.Text.Trim(),
                    (PriorityLevel)cmbPriority.SelectedItem!,
                    dtpDeadline.Value.Date);

                task.IsCompleted = chkCompleted.Checked;
                dbManager.AddTask(task);
                notifier.Notify("Task added: " + task.Title);
            }
            else
            {
                editingTask.Title = txtTitle.Text.Trim();
                editingTask.Description = txtDescription.Text.Trim();
                editingTask.Priority = (PriorityLevel)cmbPriority.SelectedItem!;
                editingTask.Deadline = dtpDeadline.Value.Date;
                editingTask.IsCompleted = chkCompleted.Checked;

                dbManager.UpdateTask(editingTask);
                notifier.Notify("Task updated: " + editingTask.Title);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (InvalidTaskDataException ex)
        {
            MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
