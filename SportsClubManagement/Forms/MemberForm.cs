using System;
using System.Windows.Forms;
using System.Collections.Generic;
using SportsClubManagement.Data;
using SportsClubManagement.Models;

namespace SportsClubManagement.Forms
{
    public partial class MemberForm : Form
    {
        private DatabaseHelper? db;
        private DataGridView dgvMembers;
        private TextBox txtFullName, txtPhone, txtEmail;
        private DateTimePicker dtpBirthDate, dtpJoinDate;
        private ComboBox cboSport, cboSearchSport;
        private Button btnAdd, btnUpdate, btnDelete, btnSearch, btnRefresh;

        public MemberForm()
        {
            InitializeComponent();
            try
            {
                db = new DatabaseHelper();
                LoadSports();
                LoadMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.dgvMembers = new DataGridView();
            this.txtFullName = new TextBox();
            this.txtPhone = new TextBox();
            this.txtEmail = new TextBox();
            this.dtpBirthDate = new DateTimePicker();
            this.dtpJoinDate = new DateTimePicker();
            this.cboSport = new ComboBox();
            this.cboSearchSport = new ComboBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnSearch = new Button();
            this.btnRefresh = new Button();

            Label lblTitle = new Label { Text = "QUẢN LÝ THÀNH VIÊN", Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold), Location = new System.Drawing.Point(300, 10), AutoSize = true };
            Label lblName = new Label { Text = "Họ tên:", Location = new System.Drawing.Point(20, 50), AutoSize = true };
            Label lblBirth = new Label { Text = "Ngày sinh:", Location = new System.Drawing.Point(20, 80), AutoSize = true };
            Label lblPhone = new Label { Text = "Điện thoại:", Location = new System.Drawing.Point(20, 110), AutoSize = true };
            Label lblEmail = new Label { Text = "Email:", Location = new System.Drawing.Point(20, 140), AutoSize = true };
            Label lblSport = new Label { Text = "Môn tập:", Location = new System.Drawing.Point(20, 170), AutoSize = true };
            Label lblJoin = new Label { Text = "Ngày tham gia:", Location = new System.Drawing.Point(20, 200), AutoSize = true };
            Label lblSearch = new Label { Text = "Tìm theo môn:", Location = new System.Drawing.Point(450, 50), AutoSize = true };

            this.txtFullName.Location = new System.Drawing.Point(120, 47);
            this.txtFullName.Size = new System.Drawing.Size(250, 23);
            this.dtpBirthDate.Location = new System.Drawing.Point(120, 77);
            this.dtpBirthDate.Size = new System.Drawing.Size(250, 23);
            this.txtPhone.Location = new System.Drawing.Point(120, 107);
            this.txtPhone.Size = new System.Drawing.Size(250, 23);
            this.txtEmail.Location = new System.Drawing.Point(120, 137);
            this.txtEmail.Size = new System.Drawing.Size(250, 23);
            this.cboSport.Location = new System.Drawing.Point(120, 167);
            this.cboSport.Size = new System.Drawing.Size(250, 23);
            this.cboSport.DropDownStyle = ComboBoxStyle.DropDownList;
            this.dtpJoinDate.Location = new System.Drawing.Point(120, 197);
            this.dtpJoinDate.Size = new System.Drawing.Size(250, 23);

            this.cboSearchSport.Location = new System.Drawing.Point(560, 47);
            this.cboSearchSport.Size = new System.Drawing.Size(200, 23);
            this.cboSearchSport.DropDownStyle = ComboBoxStyle.DropDownList;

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

            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.Location = new System.Drawing.Point(770, 45);
            this.btnSearch.Size = new System.Drawing.Size(80, 30);
            this.btnSearch.Click += btnSearch_Click;

            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.Location = new System.Drawing.Point(290, 240);
            this.btnRefresh.Size = new System.Drawing.Size(80, 30);
            this.btnRefresh.Click += btnRefresh_Click;

            this.dgvMembers.Location = new System.Drawing.Point(20, 290);
            this.dgvMembers.Size = new System.Drawing.Size(860, 250);
            this.dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMembers.MultiSelect = false;
            this.dgvMembers.SelectionChanged += dgvMembers_SelectionChanged;

            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.AddRange(new Control[] { lblTitle, lblName, lblBirth, lblPhone, lblEmail, lblSport, lblJoin, lblSearch,
                txtFullName, txtPhone, txtEmail, dtpBirthDate, dtpJoinDate, cboSport, cboSearchSport,
                btnAdd, btnUpdate, btnDelete, btnSearch, btnRefresh, dgvMembers });
            this.Text = "Quản lý Thành viên";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void LoadSports()
        {
            if (db == null) return;
            List<Sport> sports = db.GetAllSports();
            cboSport.DataSource = new List<Sport>(sports);
            cboSport.DisplayMember = "SportName";
            cboSport.ValueMember = "SportId";

            List<Sport> searchSports = new List<Sport>(sports);
            searchSports.Insert(0, new Sport { SportId = 0, SportName = "-- Tất cả --" });
            cboSearchSport.DataSource = searchSports;
            cboSearchSport.DisplayMember = "SportName";
            cboSearchSport.ValueMember = "SportId";
        }

        private void LoadMembers()
        {
            if (db == null) return;
            dgvMembers.DataSource = db.GetAllMembers();
            dgvMembers.Columns["MemberId"].HeaderText = "ID";
            dgvMembers.Columns["FullName"].HeaderText = "Họ tên";
            dgvMembers.Columns["DateOfBirth"].HeaderText = "Ngày sinh";
            dgvMembers.Columns["PhoneNumber"].HeaderText = "Điện thoại";
            dgvMembers.Columns["Email"].HeaderText = "Email";
            dgvMembers.Columns["SportName"].HeaderText = "Môn tập";
            dgvMembers.Columns["JoinDate"].HeaderText = "Ngày tham gia";
            dgvMembers.Columns["SportId"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            try
            {
                Member member = new Member
                {
                    FullName = txtFullName.Text,
                    DateOfBirth = dtpBirthDate.Value,
                    PhoneNumber = txtPhone.Text,
                    Email = txtEmail.Text,
                    SportId = (int)cboSport.SelectedValue,
                    JoinDate = dtpJoinDate.Value
                };
                db.AddMember(member);
                MessageBox.Show("Thêm thành viên thành công!");
                LoadMembers();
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
            if (dgvMembers.SelectedRows.Count > 0)
            {
                try
                {
                    Member member = new Member
                    {
                        MemberId = (int)dgvMembers.SelectedRows[0].Cells["MemberId"].Value,
                        FullName = txtFullName.Text,
                        DateOfBirth = dtpBirthDate.Value,
                        PhoneNumber = txtPhone.Text,
                        Email = txtEmail.Text,
                        SportId = (int)cboSport.SelectedValue
                    };
                    db.UpdateMember(member);
                    MessageBox.Show("Cập nhật thành công!");
                    LoadMembers();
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
            if (dgvMembers.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa?\n\nLưu ý: Tất cả dữ liệu điểm danh của thành viên này sẽ bị xóa.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        int memberId = (int)dgvMembers.SelectedRows[0].Cells["MemberId"].Value;
                        db.DeleteMember(memberId);
                        
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMembers();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            int sportId = (int)cboSearchSport.SelectedValue;
            if (sportId > 0)
            {
                dgvMembers.DataSource = db.SearchMembersBySport(sportId);
            }
            else
            {
                LoadMembers();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMembers();
            ClearForm();
        }

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvMembers.SelectedRows[0];
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                dtpBirthDate.Value = (DateTime)row.Cells["DateOfBirth"].Value;
                txtPhone.Text = row.Cells["PhoneNumber"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                cboSport.SelectedValue = (int)row.Cells["SportId"].Value;
            }
        }

        private void ClearForm()
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            dtpBirthDate.Value = DateTime.Now;
            dtpJoinDate.Value = DateTime.Now;
            if (cboSport.Items.Count > 0) cboSport.SelectedIndex = 0;
        }
    }
}
