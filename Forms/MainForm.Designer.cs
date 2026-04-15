namespace StudentTaskTracker.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView dgvTasks;
    private Button btnLoadTasks;
    private Button btnAddTask;
    private Button btnEditTask;
    private Button btnDeleteTask;
    private Button btnImport;
    private Button btnExport;
    private Button btnAddCourse;
    private FlowLayoutPanel flowHighPriority;
    private Label lblStatus;
    private Label lblHighPriority;
    private Panel panelTop;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dgvTasks = new DataGridView();
        btnLoadTasks = new Button();
        btnAddTask = new Button();
        btnEditTask = new Button();
        btnDeleteTask = new Button();
        btnImport = new Button();
        btnExport = new Button();
        btnAddCourse = new Button();
        flowHighPriority = new FlowLayoutPanel();
        lblStatus = new Label();
        lblHighPriority = new Label();
        panelTop = new Panel();
        ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
        panelTop.SuspendLayout();
        SuspendLayout();
        // panelTop
        panelTop.Controls.Add(btnLoadTasks);
        panelTop.Controls.Add(btnAddTask);
        panelTop.Controls.Add(btnEditTask);
        panelTop.Controls.Add(btnDeleteTask);
        panelTop.Controls.Add(btnImport);
        panelTop.Controls.Add(btnExport);
        panelTop.Controls.Add(btnAddCourse);
        panelTop.Dock = DockStyle.Top;
        panelTop.Location = new Point(0, 0);
        panelTop.Name = "panelTop";
        panelTop.Size = new Size(1060, 62);
        // btnLoadTasks
        btnLoadTasks.Location = new Point(12, 15);
        btnLoadTasks.Name = "btnLoadTasks";
        btnLoadTasks.Size = new Size(95, 30);
        btnLoadTasks.Text = "Load Tasks";
        btnLoadTasks.UseVisualStyleBackColor = true;
        btnLoadTasks.Click += btnLoadTasks_Click;
        // btnAddTask
        btnAddTask.Location = new Point(113, 15);
        btnAddTask.Name = "btnAddTask";
        btnAddTask.Size = new Size(95, 30);
        btnAddTask.Text = "Add Task";
        btnAddTask.UseVisualStyleBackColor = true;
        btnAddTask.Click += btnAddTask_Click;
        // btnEditTask
        btnEditTask.Location = new Point(214, 15);
        btnEditTask.Name = "btnEditTask";
        btnEditTask.Size = new Size(95, 30);
        btnEditTask.Text = "Edit Task";
        btnEditTask.UseVisualStyleBackColor = true;
        btnEditTask.Click += btnEditTask_Click;
        // btnDeleteTask
        btnDeleteTask.Location = new Point(315, 15);
        btnDeleteTask.Name = "btnDeleteTask";
        btnDeleteTask.Size = new Size(95, 30);
        btnDeleteTask.Text = "Delete Task";
        btnDeleteTask.UseVisualStyleBackColor = true;
        btnDeleteTask.Click += btnDeleteTask_Click;
        // btnImport
        btnImport.Location = new Point(416, 15);
        btnImport.Name = "btnImport";
        btnImport.Size = new Size(95, 30);
        btnImport.Text = "Import File";
        btnImport.UseVisualStyleBackColor = true;
        btnImport.Click += btnImport_Click;
        // btnExport
        btnExport.Location = new Point(517, 15);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(95, 30);
        btnExport.Text = "Export File";
        btnExport.UseVisualStyleBackColor = true;
        btnExport.Click += btnExport_Click;
        // btnAddCourse
        btnAddCourse.Location = new Point(618, 15);
        btnAddCourse.Name = "btnAddCourse";
        btnAddCourse.Size = new Size(102, 30);
        btnAddCourse.Text = "Add Course";
        btnAddCourse.UseVisualStyleBackColor = true;
        btnAddCourse.Click += btnAddCourse_Click;
        // dgvTasks
        dgvTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTasks.Location = new Point(12, 78);
        dgvTasks.MultiSelect = false;
        dgvTasks.Name = "dgvTasks";
        dgvTasks.ReadOnly = true;
        dgvTasks.RowHeadersWidth = 51;
        dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTasks.Size = new Size(760, 365);
        // lblHighPriority
        lblHighPriority.AutoSize = true;
        lblHighPriority.Location = new Point(790, 78);
        lblHighPriority.Name = "lblHighPriority";
        lblHighPriority.Size = new Size(121, 20);
        lblHighPriority.Text = "High Priority Tasks";
        // flowHighPriority
        flowHighPriority.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        flowHighPriority.AutoScroll = true;
        flowHighPriority.BorderStyle = BorderStyle.FixedSingle;
        flowHighPriority.Location = new Point(790, 106);
        flowHighPriority.Name = "flowHighPriority";
        flowHighPriority.Size = new Size(250, 337);
        // lblStatus
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 456);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(49, 20);
        lblStatus.Text = "Ready";
        // MainForm
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1060, 485);
        Controls.Add(lblStatus);
        Controls.Add(lblHighPriority);
        Controls.Add(flowHighPriority);
        Controls.Add(dgvTasks);
        Controls.Add(panelTop);
        Name = "MainForm";
        Text = "Student Task Tracker";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
        panelTop.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}
