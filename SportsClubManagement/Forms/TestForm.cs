using System;
using System.Windows.Forms;

namespace SportsClubManagement.Forms
{
    public class TestForm : Form
    {
        public TestForm()
        {
            this.Text = "Test Form";
            this.Size = new System.Drawing.Size(400, 300);
            
            Label label = new Label();
            label.Text = "Ứng dụng đã chạy thành công!";
            label.Location = new System.Drawing.Point(100, 100);
            label.AutoSize = true;
            
            this.Controls.Add(label);
        }
    }
}
