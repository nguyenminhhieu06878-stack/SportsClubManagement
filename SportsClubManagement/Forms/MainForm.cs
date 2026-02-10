using System;
using System.Windows.Forms;

namespace SportsClubManagement.Forms
{
    public partial class MainForm : Form
    {
        private Button btnMembers, btnSports, btnSchedules, btnAttendance;
        private Label lblTitle;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            btnMembers = new Button();
            btnSports = new Button();
            btnSchedules = new Button();
            btnAttendance = new Button();
            lblTitle = new Label();
            
            SuspendLayout();
            BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            lblTitle.Location = new System.Drawing.Point(120, 40);
            lblTitle.Text = "QUẢN LÝ CÂU LẠC BỘ THỂ THAO";
            
            btnMembers.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            btnMembers.FlatStyle = FlatStyle.Flat;
            btnMembers.FlatAppearance.BorderSize = 0;
            btnMembers.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            btnMembers.ForeColor = System.Drawing.Color.White;
            btnMembers.Location = new System.Drawing.Point(150, 130);
            btnMembers.Size = new System.Drawing.Size(400, 70);
            btnMembers.Text = " Quản lý Thành viên";
            btnMembers.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMembers.Click += (s, e) => new MemberForm().ShowDialog();
            
            btnSports.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            btnSports.FlatStyle = FlatStyle.Flat;
            btnSports.FlatAppearance.BorderSize = 0;
            btnSports.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            btnSports.ForeColor = System.Drawing.Color.White;
            btnSports.Location = new System.Drawing.Point(150, 220);
            btnSports.Size = new System.Drawing.Size(400, 70);
            btnSports.Text = " Quản lý Môn tập";
            btnSports.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSports.Click += (s, e) => new SportForm().ShowDialog();
            
            btnSchedules.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            btnSchedules.FlatStyle = FlatStyle.Flat;
            btnSchedules.FlatAppearance.BorderSize = 0;
            btnSchedules.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            btnSchedules.ForeColor = System.Drawing.Color.White;
            btnSchedules.Location = new System.Drawing.Point(150, 310);
            btnSchedules.Size = new System.Drawing.Size(400, 70);
            btnSchedules.Text = " Quản lý Lịch tập";
            btnSchedules.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSchedules.Click += (s, e) => new ScheduleForm().ShowDialog();
            
            btnAttendance.BackColor = System.Drawing.Color.FromArgb(139, 92, 246);
            btnAttendance.FlatStyle = FlatStyle.Flat;
            btnAttendance.FlatAppearance.BorderSize = 0;
            btnAttendance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            btnAttendance.ForeColor = System.Drawing.Color.White;
            btnAttendance.Location = new System.Drawing.Point(150, 400);
            btnAttendance.Size = new System.Drawing.Size(400, 70);
            btnAttendance.Text = " Điểm danh";
            btnAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAttendance.Click += (s, e) => new AttendanceForm().ShowDialog();
            
            ClientSize = new System.Drawing.Size(700, 520);
            Controls.Add(lblTitle);
            Controls.Add(btnMembers);
            Controls.Add(btnSports);
            Controls.Add(btnSchedules);
            Controls.Add(btnAttendance);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Câu lạc bộ Thể thao";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
