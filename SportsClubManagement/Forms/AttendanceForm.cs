using System;
using System.Windows.Forms;
using System.Collections.Generic;
using SportsClubManagement.Data;
using SportsClubManagement.Models;

namespace SportsClubManagement.Forms
{
    public partial class AttendanceForm : Form
    {
        private DatabaseHelper? db;
        private DataGridView dgvSchedules, dgvMembers, dgvAttendance;
        private Button btnCheckIn, btnViewHistory, btnRefresh;
        private int selectedScheduleId = 0;

        public AttendanceForm()
        {
            InitializeComponent();
            try
            {
                db = new DatabaseHelper();
                LoadSchedules();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.dgvSchedules = new DataGridView();
            this.dgvMembers = new DataGridView();
            this.dgvAttendance = new DataGridView();
            this.btnCheckIn = new Button();
            this.btnViewHistory = new Button();
            this.btnRefresh = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).BeginInit();
            this.SuspendLayout();

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);

            Label lblTitle = new Label
            {
                Text = "✓ ĐIỂM DANH BUỔI TẬP",
                Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(30, 58, 138),
                Location = new System.Drawing.Point(300, 20),
                AutoSize = true
            };

            Label lblSchedules = new Label
            {
                Text = "Chọn buổi tập:",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(30, 70),
                AutoSize = true
            };

            Label lblMembers = new Label
            {
                Text = "Danh sách thành viên:",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(30, 250),
                AutoSize = true
            };

            Label lblAttendance = new Label
            {
                Text = "Đã điểm danh:",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(500, 250),
                AutoSize = true
            };

            // dgvSchedules
            this.dgvSchedules.Location = new System.Drawing.Point(30, 100);
            this.dgvSchedules.Size = new System.Drawing.Size(840, 120);
            this.dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedules.BackgroundColor = System.Drawing.Color.White;
            this.dgvSchedules.BorderStyle = BorderStyle.None;
            this.dgvSchedules.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvSchedules.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvSchedules.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.dgvSchedules.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSchedules.EnableHeadersVisualStyles = false;
            this.dgvSchedules.AllowUserToAddRows = false;
            this.dgvSchedules.SelectionChanged += dgvSchedules_SelectionChanged;

            // dgvMembers
            this.dgvMembers.Location = new System.Drawing.Point(30, 280);
            this.dgvMembers.Size = new System.Drawing.Size(440, 220);
            this.dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMembers.BackgroundColor = System.Drawing.Color.White;
            this.dgvMembers.BorderStyle = BorderStyle.None;
            this.dgvMembers.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvMembers.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvMembers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvMembers.EnableHeadersVisualStyles = false;
            this.dgvMembers.AllowUserToAddRows = false;

            // dgvAttendance
            this.dgvAttendance.Location = new System.Drawing.Point(500, 280);
            this.dgvAttendance.Size = new System.Drawing.Size(370, 220);
            this.dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAttendance.BackgroundColor = System.Drawing.Color.White;
            this.dgvAttendance.BorderStyle = BorderStyle.None;
            this.dgvAttendance.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvAttendance.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvAttendance.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.dgvAttendance.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAttendance.EnableHeadersVisualStyles = false;
            this.dgvAttendance.AllowUserToAddRows = false;

            // Buttons
            this.btnCheckIn.Text = "✓ Điểm danh";
            this.btnCheckIn.Location = new System.Drawing.Point(30, 520);
            this.btnCheckIn.Size = new System.Drawing.Size(140, 40);
            this.btnCheckIn.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnCheckIn.ForeColor = System.Drawing.Color.White;
            this.btnCheckIn.FlatStyle = FlatStyle.Flat;
            this.btnCheckIn.FlatAppearance.BorderSize = 0;
            this.btnCheckIn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCheckIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckIn.Click += btnCheckIn_Click;

            this.btnViewHistory.Text = "📊 Lịch sử";
            this.btnViewHistory.Location = new System.Drawing.Point(180, 520);
            this.btnViewHistory.Size = new System.Drawing.Size(140, 40);
            this.btnViewHistory.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnViewHistory.ForeColor = System.Drawing.Color.White;
            this.btnViewHistory.FlatStyle = FlatStyle.Flat;
            this.btnViewHistory.FlatAppearance.BorderSize = 0;
            this.btnViewHistory.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnViewHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewHistory.Click += btnViewHistory_Click;

            this.btnRefresh.Text = "🔄 Làm mới";
            this.btnRefresh.Location = new System.Drawing.Point(330, 520);
            this.btnRefresh.Size = new System.Drawing.Size(140, 40);
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Click += btnRefresh_Click;

            this.ClientSize = new System.Drawing.Size(900, 580);
            this.Controls.AddRange(new Control[] { lblTitle, lblSchedules, lblMembers, lblAttendance,
                dgvSchedules, dgvMembers, dgvAttendance, btnCheckIn, btnViewHistory, btnRefresh });
            this.Text = "Điểm danh";
            this.StartPosition = FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadSchedules()
        {
            if (db == null) return;
            var schedules = db.GetAllSchedules();
            // Chỉ hiển thị lịch từ hôm nay trở đi
            var upcomingSchedules = schedules.FindAll(s => s.SessionDate >= DateTime.Now.Date);
            dgvSchedules.DataSource = upcomingSchedules;
            
            if (dgvSchedules.Columns.Count > 0)
            {
                dgvSchedules.Columns["ScheduleId"].HeaderText = "ID";
                dgvSchedules.Columns["SportName"].HeaderText = "Môn tập";
                dgvSchedules.Columns["SessionDate"].HeaderText = "Ngày";
                dgvSchedules.Columns["StartTime"].HeaderText = "Giờ bắt đầu";
                dgvSchedules.Columns["EndTime"].HeaderText = "Giờ kết thúc";
                dgvSchedules.Columns["Location"].HeaderText = "Địa điểm";
                dgvSchedules.Columns["Instructor"].HeaderText = "HLV";
                dgvSchedules.Columns["SportId"].Visible = false;
            }
        }

        private void dgvSchedules_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSchedules.SelectedRows.Count > 0)
            {
                selectedScheduleId = (int)dgvSchedules.SelectedRows[0].Cells["ScheduleId"].Value;
                int sportId = (int)dgvSchedules.SelectedRows[0].Cells["SportId"].Value;
                LoadMembersBySport(sportId);
                LoadAttendance();
            }
        }

        private void LoadMembersBySport(int sportId)
        {
            if (db == null) return;
            var members = db.SearchMembersBySport(sportId);
            dgvMembers.DataSource = members;
            
            if (dgvMembers.Columns.Count > 0)
            {
                dgvMembers.Columns["MemberId"].HeaderText = "ID";
                dgvMembers.Columns["FullName"].HeaderText = "Họ tên";
                dgvMembers.Columns["PhoneNumber"].HeaderText = "SĐT";
                dgvMembers.Columns["SportName"].Visible = false;
                dgvMembers.Columns["DateOfBirth"].Visible = false;
                dgvMembers.Columns["Email"].Visible = false;
                dgvMembers.Columns["SportId"].Visible = false;
                dgvMembers.Columns["JoinDate"].Visible = false;
            }
        }

        private void LoadAttendance()
        {
            if (db == null || selectedScheduleId == 0) return;
            var attendances = db.GetAttendanceBySchedule(selectedScheduleId);
            dgvAttendance.DataSource = attendances;
            
            if (dgvAttendance.Columns.Count > 0)
            {
                dgvAttendance.Columns["MemberName"].HeaderText = "Họ tên";
                dgvAttendance.Columns["CheckInTime"].HeaderText = "Giờ check-in";
                dgvAttendance.Columns["IsPresent"].HeaderText = "Có mặt";
                dgvAttendance.Columns["AttendanceId"].Visible = false;
                dgvAttendance.Columns["ScheduleId"].Visible = false;
                dgvAttendance.Columns["MemberId"].Visible = false;
                dgvAttendance.Columns["SportName"].Visible = false;
                dgvAttendance.Columns["SessionDate"].Visible = false;
                dgvAttendance.Columns["StartTime"].Visible = false;
                dgvAttendance.Columns["Notes"].Visible = false;
            }
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            
            if (selectedScheduleId == 0)
            {
                MessageBox.Show("Vui lòng chọn buổi tập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn thành viên cần điểm danh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int memberId = (int)dgvMembers.SelectedRows[0].Cells["MemberId"].Value;
                
                // Kiểm tra đã điểm danh chưa
                if (db.CheckAttendanceExists(selectedScheduleId, memberId))
                {
                    MessageBox.Show("Thành viên này đã được điểm danh rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Attendance attendance = new Attendance
                {
                    ScheduleId = selectedScheduleId,
                    MemberId = memberId,
                    IsPresent = true,
                    CheckInTime = DateTime.Now,
                    Notes = ""
                };

                db.AddAttendance(attendance);
                MessageBox.Show("Điểm danh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAttendance();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn thành viên để xem lịch sử!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int memberId = (int)dgvMembers.SelectedRows[0].Cells["MemberId"].Value;
            string memberName = dgvMembers.SelectedRows[0].Cells["FullName"].Value.ToString();
            
            var history = db.GetAttendanceByMember(memberId);
            
            string message = $"Lịch sử điểm danh của {memberName}:\n\n";
            message += $"Tổng số buổi: {history.Count}\n\n";
            
            foreach (var att in history)
            {
                message += $"• {att.SessionDate:dd/MM/yyyy} - {att.SportName} - {att.StartTime}\n";
            }
            
            MessageBox.Show(message, "Lịch sử điểm danh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSchedules();
            if (selectedScheduleId > 0)
            {
                LoadAttendance();
            }
        }
    }
}
