namespace StudentTaskTracker.Forms;

partial class CourseForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblCourseName;
    private Label lblCredit;
    private TextBox txtCourseName;
    private NumericUpDown numCredit;
    private Button btnSaveCourse;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblCourseName = new Label();
        lblCredit = new Label();
        txtCourseName = new TextBox();
        numCredit = new NumericUpDown();
        btnSaveCourse = new Button();
        ((System.ComponentModel.ISupportInitialize)numCredit).BeginInit();
        SuspendLayout();
        // lblCourseName
        lblCourseName.AutoSize = true;
        lblCourseName.Location = new Point(24, 28);
        lblCourseName.Text = "Course Name";
        // txtCourseName
        txtCourseName.Location = new Point(140, 25);
        txtCourseName.Size = new Size(220, 27);
        // lblCredit
        lblCredit.AutoSize = true;
        lblCredit.Location = new Point(24, 76);
        lblCredit.Text = "Credit";
        // numCredit
        numCredit.Location = new Point(140, 74);
        numCredit.Minimum = 1;
        numCredit.Maximum = 10;
        numCredit.Value = 3;
        numCredit.Size = new Size(100, 27);
        // btnSaveCourse
        btnSaveCourse.Location = new Point(140, 123);
        btnSaveCourse.Size = new Size(120, 34);
        btnSaveCourse.Text = "Save Course";
        btnSaveCourse.UseVisualStyleBackColor = true;
        btnSaveCourse.Click += btnSaveCourse_Click;
        // CourseForm
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(390, 190);
        Controls.Add(lblCourseName);
        Controls.Add(txtCourseName);
        Controls.Add(lblCredit);
        Controls.Add(numCredit);
        Controls.Add(btnSaveCourse);
        Name = "CourseForm";
        Text = "Add Course";
        ((System.ComponentModel.ISupportInitialize)numCredit).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
