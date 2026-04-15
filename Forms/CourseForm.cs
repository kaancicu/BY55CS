using StudentTaskTracker.Models;
using StudentTaskTracker.Services;

namespace StudentTaskTracker.Forms;

public partial class CourseForm : Form
{
    private readonly DatabaseManager dbManager;

    public CourseForm(DatabaseManager manager)
    {
        InitializeComponent();
        dbManager = manager;
    }

    private void btnSaveCourse_Click(object sender, EventArgs e)
    {
        try
        {
            Course course = new(txtCourseName.Text.Trim(), (int)numCredit.Value);
            dbManager.AddCourse(course);
            MessageBox.Show("Course added.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
