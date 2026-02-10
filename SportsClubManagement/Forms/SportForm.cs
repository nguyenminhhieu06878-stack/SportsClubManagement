using System;
using System.Windows.Forms;
using SportsClubManagement.Data;
using SportsClubManagement.Models;
using Microsoft.Data.SqlClient;

namespace SportsClubManagement.Forms
{
    public partial class SportForm : Form
    {
        private DatabaseHelper? db;
        private DataGridView dgvSports;
        private TextBox txtSportName, txtDescription;
        private Button btnAdd, btnUpdate, btnRefresh, btnDelete, btnReindex;
        private int selectedSportId = 0;

        public SportForm()
        {
            InitializeComponent();
            try
            {
                db = new DatabaseHelper();
                LoadSports();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.dgvSports = new DataGridView();
            this.txtSportName = new TextBox();
            this.txtDescription = new TextBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnRefresh = new Button();
            this.btnDelete = new Button();
            this.btnReindex = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSports)).BeginInit();
            this.SuspendLayout();

            // Form
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);

            Label lblTitle = new Label { 
                Text = "⚽ QUẢN LÝ MÔN TẬP", 
                Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold), 
                ForeColor = System.Drawing.Color.FromArgb(30, 58, 138),
                Location = new System.Drawing.Point(180, 20), 
                AutoSize = true 
            };
            
            Label lblName = new Label { 
                Text = "Tên môn tập:", 
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(30, 80), 
                AutoSize = true 
            };
            
            Label lblDesc = new Label { 
                Text = "Mô tả:", 
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(30, 120), 
                AutoSize = true 
            };

            this.txtSportName.Location = new System.Drawing.Point(140, 77);
            this.txtSportName.Size = new System.Drawing.Size(400, 27);
            this.txtSportName.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtDescription.Location = new System.Drawing.Point(140, 117);
            this.txtDescription.Size = new System.Drawing.Size(400, 80);
            this.txtDescription.Multiline = true;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.btnAdd.Text = "➕ Thêm";
            this.btnAdd.Location = new System.Drawing.Point(140, 210);
            this.btnAdd.Size = new System.Drawing.Size(90, 40);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Click += btnAdd_Click;

            this.btnUpdate.Text = "✏️ Cập nhật";
            this.btnUpdate.Location = new System.Drawing.Point(240, 210);
            this.btnUpdate.Size = new System.Drawing.Size(110, 40);
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Click += btnUpdate_Click;

            this.btnDelete.Text = "🗑️ Xóa";
            this.btnDelete.Location = new System.Drawing.Point(360, 210);
            this.btnDelete.Size = new System.Drawing.Size(90, 40);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Click += btnDelete_Click;

            this.btnReindex.Text = "🔢 Sắp xếp ID";
            this.btnReindex.Location = new System.Drawing.Point(460, 210);
            this.btnReindex.Size = new System.Drawing.Size(120, 40);
            this.btnReindex.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.btnReindex.ForeColor = System.Drawing.Color.White;
            this.btnReindex.FlatStyle = FlatStyle.Flat;
            this.btnReindex.FlatAppearance.BorderSize = 0;
            this.btnReindex.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReindex.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReindex.Click += btnReindex_Click;

            this.btnRefresh.Text = "🔄 Làm mới";
            this.btnRefresh.Location = new System.Drawing.Point(590, 210);
            this.btnRefresh.Size = new System.Drawing.Size(110, 40);
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Click += btnRefresh_Click;

            this.dgvSports.Location = new System.Drawing.Point(30, 270);
            this.dgvSports.Size = new System.Drawing.Size(670, 180);
            this.dgvSports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSports.BackgroundColor = System.Drawing.Color.White;
            this.dgvSports.BorderStyle = BorderStyle.None;
            this.dgvSports.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvSports.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvSports.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.dgvSports.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSports.EnableHeadersVisualStyles = false;
            this.dgvSports.AllowUserToAddRows = false;
            this.dgvSports.SelectionChanged += dgvSports_SelectionChanged;

            this.ClientSize = new System.Drawing.Size(730, 480);
            this.Controls.AddRange(new Control[] { lblTitle, lblName, lblDesc, txtSportName, txtDescription, btnAdd, btnUpdate, btnDelete, btnReindex, btnRefresh, dgvSports });
            this.Text = "Quản lý Môn tập";
            this.StartPosition = FormStartPosition.CenterScreen;
            
            ((System.ComponentModel.ISupportInitialize)(this.dgvSports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadSports()
        {
            if (db == null) return;
            dgvSports.DataSource = db.GetAllSports();
            dgvSports.Columns["SportId"].HeaderText = "ID";
            dgvSports.Columns["SportName"].HeaderText = "Tên môn tập";
            dgvSports.Columns["Description"].HeaderText = "Mô tả";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            try
            {
                if (string.IsNullOrWhiteSpace(txtSportName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên môn tập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Sport sport = new Sport
                {
                    SportName = txtSportName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };
                db.AddSport(sport);
                MessageBox.Show("Thêm môn tập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSports();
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
            
            if (selectedSportId == 0)
            {
                MessageBox.Show("Vui lòng chọn môn tập cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSportName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên môn tập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Sport sport = new Sport
                {
                    SportId = selectedSportId,
                    SportName = txtSportName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };
                db.UpdateSport(sport);
                MessageBox.Show("Cập nhật môn tập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSports();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSports();
            ClearForm();
        }

        private void dgvSports_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSports.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvSports.SelectedRows[0];
                selectedSportId = (int)row.Cells["SportId"].Value;
                txtSportName.Text = row.Cells["SportName"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value.ToString();
            }
        }

        private void ClearForm()
        {
            selectedSportId = 0;
            txtSportName.Clear();
            txtDescription.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            
            if (selectedSportId == 0)
            {
                MessageBox.Show("Vui lòng chọn môn tập cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa môn tập này?\n\nCảnh báo: Tất cả lịch tập và điểm danh liên quan sẽ bị xóa!\nThành viên sẽ được chuyển về chưa có môn tập.", 
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    db.DeleteSport(selectedSportId);
                    
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSports();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnReindex_Click(object sender, EventArgs e)
        {
            if (db == null) return;
            if (MessageBox.Show("Bạn có chắc muốn sắp xếp lại ID?\n\nCẢNH BÁO: Tất cả thành viên sẽ bị bỏ môn tập!\nTất cả lịch tập và điểm danh sẽ bị xóa!\n\nThao tác này sẽ đánh số lại tất cả ID từ 1.", 
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    db.ReindexSports();
                    MessageBox.Show("Đã sắp xếp lại ID thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSports();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
