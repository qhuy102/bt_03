using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace bt_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ TextBox
            string lastName = txtLast.Text;
            string firstName = txtFirst.Text;
            string phone = txtPhone.Text;

            // Kiểm tra dữ liệu nhập vào có hợp lệ không (tùy chọn)
            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ và Tên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Tạo một ListViewItem mới
            // Lưu ý: Item đầu tiên luôn được gán cho cột đầu tiên (Last Name)
            ListViewItem item = new ListViewItem(lastName);

            // 3. Thêm các SubItem (cột con)
            item.SubItems.Add(firstName); // Gán cho cột First Name
            item.SubItems.Add(phone);     // Gán cho cột Phone

            // 4. Thêm Item vào ListView
            lvStudent.Items.Add(item);

            // 5. Xóa nội dung trong TextBox sau khi thêm
            txtLast.Clear();
            txtFirst.Clear();
            txtPhone.Clear();
            txtLast.Focus(); // Đưa con trỏ về ô đầu tiên
        }

        private void lvStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvStudent.SelectedItems.Count == 0)
                return;

            ListViewItem item = lvStudent.SelectedItems[0];

            txtLast.Text = item.SubItems[0].Text;
            txtFirst.Text = item.SubItems[1].Text;
            txtPhone.Text = item.SubItems[2].Text;
        }
    }
    }

