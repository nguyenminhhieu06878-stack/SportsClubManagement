using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SportsClubManagement.Data;
using SportsClubManagement.Models;

namespace SportsClubManagement.Forms
{
    public partial class ScheduleForm : Form
    {
        private DatabaseHelper? db;
        private DataGridView dgvSchedules;
        private ComboBox cboSport;
        private DateTimePicker dtpSessionDate, dtpFilterDate;
        private TextBox txtLocation, txtInstructor;
        private DateTimePicker dtpStartTime, dtpEndTime;
        private Button btnAdd, btnUpdate, btnDelete, btnFilter, btnRefresh, btnExportWeek;

        public ScheduleForm()
        {
            InitializeComponent();
            try
            {
                db = new DatabaseHelper();
                LoadSports();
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
            this.cboSport = new ComboBox();
            this.dtpSessionDate = new DateTimePicker();
            this.dtpFilterDate = new DateTimePicker();
            this.txtLocation = new TextBox();
            this.txtInstructor = new TextBox();
            this.dtpStartTime = new DateTimePicker();
            this.dtpEndTime = new DateTimePicker();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnFilter = new Button();
            this.btnRefresh = new Button();
            this.btnExportWeek = new Button();

            Label lblTitle = new Label { Text = "QUẢN LÝ LỊCH TẬP", Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold), Location = new System.Drawing.Point(300, 10), AutoSize = true };
            Label lblSport = new Label { Text = "Môn tập:", Location = new System.Drawing.Point(20, 50), AutoSize = true };
            Label lblDate = new Label { Text = "Ngày tập:", Location = new System.Drawing.Point(20, 80), AutoSize = true };
            Label lblStart = new Label { Text = "Giờ bắt đầu:", Location = new System.Drawing.Point(20, 110), AutoSize = true };
            Label lblEnd = new Label { Text = "Giờ kết thúc:", Location = new System.Drawing.Point(20, 140), AutoSize = true };
            Label lblLoc = new Label { Text = "Địa điểm:", Location = new System.Drawing.Point(20, 170), AutoSize = true };
            Label lblInst = new Label { Text = "Huấn luyện viên:", Location = new System.Drawing.Point(20, 200), AutoSize = true };
            Label lblFilter = new Label { Text = "Lọc theo ngày:", Location = new System.Drawing.Point(450, 50), AutoSize = true };

            this.cboSport.Location = new System.Drawing.Point(140, 47);
            this.cboSport.Size = new System.Drawing.Size(250, 23);
            this.cboSport.DropDownStyle = ComboBoxStyle.DropDownList;

            this.dtpSessionDate.Location = new System.Drawing.Point(140, 77);
            this.dtpSessionDate.Size = new System.Drawing.Size(250, 23);

            this.dtpStartTime.Location = new System.Drawing.Point(140, 107);
            this.dtpStartTime.Size = new System.Drawing.Size(250, 23);
            this.dtpStartTime.Format = DateTimePickerFormat.Time;
            this.dtpStartTime.ShowUpDown = true;

            this.dtpEndTime.Location = new System.Drawing.Point(140, 137);
            this.dtpEndTime.Size = new System.Drawing.Size(250, 23);
            this.dtpEndTime.Format = DateTimePickerFormat.Time;
            this.dtpEndTime.ShowUpDown = true;

            this.txtLocation.Location = new System.Drawing.Point(140, 167);
            this.txtLocation.Size = new System.Drawing.Size(250, 23);

            this.txtInstructor.Location = new System.Drawing.Point(140, 197);
            this.txtInstructor.Size = new System.Drawing.Size(250, 23);

            this.dtpFilterDate.Location = new System.Drawing.Point(560, 47);
            this.dtpFilterDate.Size = new System.Drawing.Size(200, 23);

            this.btnAdd.Text = "Thêm";
            this.btnAdd.Location = new System.Drawing.Point(20, 240);
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.Click += btnAdd_Click;

            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.Location = new System.Drawing.Point(110, 240);
            this.btnUpdate.Size = new System.Drawing.Size(80, 30);
            this.btnUpdate.Click += btnUpdate_Click;

            this.btnDelete.Text = "Xóa";
            this.btnDelete.Location = new System.Drawing.Point(200, 240);
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.Click += btnDelete_Click;

            this.btnFilter.Text = "Lọc";
            this.btnFilter.Location = new System.Drawing.Point(770, 45);
            this.btnFilter.Size = new System.Drawing.Size(80, 30);
            this.btnFilter.Click += btnFilter_Click;

            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.Location = new System.Drawing.Point(290, 240);
            this.btnRefresh.Size = new System.Drawing.Size(80, 30);
            this.btnRefresh.Click += btnRefresh_Click;

            this.btnExportWeek.Text = "Xuất lịch tuần";
            this.btnExportWeek.Location = new System.Drawing.Point(380, 240);
            this.btnExportWeek.Size = new System.Drawing.Size(120, 30);
            this.btnExportWeek.Click += btnExportWeek_Click;

            this.dgvSchedules.Location = new System.Drawing.Point(20, 290);
            this.dgvSchedules.Size = new System.Drawing.Size(860, 250);
            this.dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedules.MultiSelect = false;
            this.dgvSchedules.SelectionChanged += dgvSchedules_SelectionChanged;

            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.AddRange(new Control[] { lblTitle, lblSport, lblDate, lblStart, lblEnd, lblLoc, lblInst, lblFilter,
                cboSport, dtpSessionDate, dtpStartTime, dtpEndTime, txtLocation, txtInstructor, dtpFilterDate,
                btnAdd, btnUpdate, btnDelete, btnFilter, btnRefresh, btnExportWeek, dgvSchedules });
            this.Text = "Quản lý Lịch tập";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void LoadSports()
        {
            if (db == null) return;
            List<Sport> sports = db.GetAllSports();
            cboSport.DataSource = sports;
            cboSport.DisplayMember = "SportName";
            cboSport.ValueMember = "SportId";
        }

        private void LoadSchedules()
        {
            if (db == null) return;
            dgvSchedules.DataSource = db.GetAllSchedules();
            dgvSchedules.Columns["ScheduleId"].HeaderText = "ID";
            dgvSchedules.Columns["SportName"].HeaderText = "Môn tập";
            dgvSchedules.Columns["SessionDate"].HeaderText = "Ngày tập";
            dgvSchedules.Columns["StartTime"].HeaderText = "Giờ bắt đầu";
            dgvSchedules.Columns["EndTime"].HeaderText = "Giờ kết thúc";
            dgvSchedules.Columns["Location"].HeaderText = "Địa điểm";
            dgvSchedules.Columns["Instructor"].HeaderText = "HLV";
            dgvSchedules.Columns["SportId"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            try
            {
                Schedule schedule = new Schedule
                {
                    SportId = (int)cboSport.SelectedValue,
                    SessionDate = dtpSessionDate.Value.Date,
                    StartTime = dtpStartTime.Value.TimeOfDay,
                    EndTime = dtpEndTime.Value.TimeOfDay,
                    Location = txtLocation.Text,
                    Instructor = txtInstructor.Text
                };
                db.AddSchedule(schedule);
                MessageBox.Show("Thêm lịch tập thành công!");
                LoadSchedules();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            if (dgvSchedules.SelectedRows.Count > 0)
            {
                try
                {
                    Schedule schedule = new Schedule
                    {
                        ScheduleId = (int)dgvSchedules.SelectedRows[0].Cells["ScheduleId"].Value,
                        SportId = (int)cboSport.SelectedValue,
                        SessionDate = dtpSessionDate.Value.Date,
                        StartTime = dtpStartTime.Value.TimeOfDay,
                        EndTime = dtpEndTime.Value.TimeOfDay,
                        Location = txtLocation.Text,
                        Instructor = txtInstructor.Text
                    };
                    db.UpdateSchedule(schedule);
                    MessageBox.Show("Cập nhật thành công!");
                    LoadSchedules();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            if (dgvSchedules.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        int scheduleId = (int)dgvSchedules.SelectedRows[0].Cells["ScheduleId"].Value;
                        db.DeleteSchedule(scheduleId);
                        
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSchedules();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            dgvSchedules.DataSource = db.FilterSchedulesByDate(dtpFilterDate.Value);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSchedules();
            ClearForm();
        }

        private void btnExportWeek_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            try
            {
                DateTime startDate = dtpFilterDate.Value.Date;
                List<Schedule> schedules = db.GetWeeklySchedule(startDate);

                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FileName = $"LichTap_Tuan_{startDate:ddMMyyyy}.csv";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder csv = new StringBuilder();
                    csv.AppendLine("Ngày tập,Môn tập,Giờ bắt đầu,Giờ kết thúc,Địa điểm,Huấn luyện viên");

                    foreach (var schedule in schedules)
                    {
                        csv.AppendLine($"{schedule.SessionDate:dd/MM/yyyy},{schedule.SportName},{schedule.StartTime},{schedule.EndTime},{schedule.Location},{schedule.Instructor}");
                    }

                    File.WriteAllText(saveDialog.FileName, csv.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất file CSV thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvSchedules_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSchedules.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvSchedules.SelectedRows[0];
                cboSport.SelectedValue = (int)row.Cells["SportId"].Value;
                dtpSessionDate.Value = (DateTime)row.Cells["SessionDate"].Value;
                dtpStartTime.Value = DateTime.Today.Add((TimeSpan)row.Cells["StartTime"].Value);
                dtpEndTime.Value = DateTime.Today.Add((TimeSpan)row.Cells["EndTime"].Value);
                txtLocation.Text = row.Cells["Location"].Value.ToString();
                txtInstructor.Text = row.Cells["Instructor"].Value.ToString();
            }
        }

        private void ClearForm()
        {
            txtLocation.Clear();
            txtInstructor.Clear();
            dtpSessionDate.Value = DateTime.Now;
            dtpStartTime.Value = DateTime.Now;
            dtpEndTime.Value = DateTime.Now;
            if (cboSport.Items.Count > 0) cboSport.SelectedIndex = 0;
        }
    }
}
