using System;
using System.Windows.Forms;

namespace CuoiKy_LTDT
{
    public partial class fMenu : Form
    {
        public fMenu()
        {
            InitializeComponent();
        }

        private void fMenu_Load(object sender, EventArgs e)
        {
            // Không cần làm gì đặc biệt khi load nữa
        }

        // 1. Mở form Giới Thiệu
        private void btnGioiThieu_Click(object sender, EventArgs e)
        {
            fGioiThieu f = new fGioiThieu();
            f.ShowDialog(); // ShowDialog để hiện form đè lên trên, người dùng phải tắt nó mới quay lại menu được
        }

        // 2. Mở form Lý Thuyết
        private void btnLyThuyet_Click(object sender, EventArgs e)
        {
            fLyThuyet f = new fLyThuyet();
            f.ShowDialog();
        }

        // 3. Mở form Hướng Dẫn
        private void btnHuongDan_Click(object sender, EventArgs e)
        {
            fHuongDan f = new fHuongDan();
            f.ShowDialog();
        }

        // 4. Vào chương trình chính
        private void btnBatDau_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn Menu
            fUI1 mainForm = new fUI1();
            mainForm.ShowDialog(); // Hiện form chính
            this.Show(); // Hiện lại Menu khi đóng form chính
        }
    }
}