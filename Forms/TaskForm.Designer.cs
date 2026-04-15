namespace StudentTaskTracker.Forms;

partial class TaskForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle;
    private Label lblDescription;
    private Label lblPriority;
    private Label lblDeadline;
    private TextBox txtTitle;
    private TextBox txtDescription;
    private ComboBox cmbPriority;
    private DateTimePicker dtpDeadline;
    private CheckBox chkCompleted;
    private Button btnSave;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblDescription = new Label();
        lblPriority = new Label();
        lblDeadline = new Label();
        txtTitle = new TextBox();
        txtDescription = new TextBox();
        cmbPriority = new ComboBox();
        dtpDeadline = new DateTimePicker();
        chkCompleted = new CheckBox();
        btnSave = new Button();
        SuspendLayout();
        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(25, 25);
        lblTitle.Text = "Title";
        // txtTitle
        txtTitle.Location = new Point(130, 22);
        txtTitle.Size = new Size(250, 27);
        // lblDescription
        lblDescription.AutoSize = true;
        lblDescription.Location = new Point(25, 68);
        lblDescription.Text = "Description";
        // txtDescription
        txtDescription.Location = new Point(130, 65);
        txtDescription.Multiline = true;
        txtDescription.Size = new Size(250, 80);
        // lblPriority
        lblPriority.AutoSize = true;
        lblPriority.Location = new Point(25, 165);
        lblPriority.Text = "Priority";
        // cmbPriority
        cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPriority.Location = new Point(130, 162);
        cmbPriority.Size = new Size(150, 28);
        // lblDeadline
        lblDeadline.AutoSize = true;
        lblDeadline.Location = new Point(25, 208);
        lblDeadline.Text = "Deadline";
        // dtpDeadline
        dtpDeadline.Location = new Point(130, 205);
        dtpDeadline.Size = new Size(250, 27);
        // chkCompleted
        chkCompleted.AutoSize = true;
        chkCompleted.Location = new Point(130, 248);
        chkCompleted.Text = "Completed";
        // btnSave
        btnSave.Location = new Point(130, 290);
        btnSave.Size = new Size(120, 34);
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        // TaskForm
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 350);
        Controls.Add(lblTitle);
        Controls.Add(txtTitle);
        Controls.Add(lblDescription);
        Controls.Add(txtDescription);
        Controls.Add(lblPriority);
        Controls.Add(cmbPriority);
        Controls.Add(lblDeadline);
        Controls.Add(dtpDeadline);
        Controls.Add(chkCompleted);
        Controls.Add(btnSave);
        Name = "TaskForm";
        Text = "Task";
        ResumeLayout(false);
        PerformLayout();
    }
}
