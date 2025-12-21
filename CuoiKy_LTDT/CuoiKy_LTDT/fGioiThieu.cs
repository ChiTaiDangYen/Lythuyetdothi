using System;
using System.Drawing;
using System.Windows.Forms;

namespace CuoiKy_LTDT
{
    public partial class fGioiThieu : Form
    {
        public fGioiThieu()
        {
            InitializeComponent();
        }

        private void fGioiThieu_Load(object sender, EventArgs e)
        {
            // --- 1. TRANG TRÍ TIÊU ĐỀ ---
            rtbContent.SelectionAlignment = HorizontalAlignment.Center;
            rtbContent.SelectionFont = new Font("Segoe UI", 16, FontStyle.Bold);
            rtbContent.SelectionColor = Color.DarkBlue;
            rtbContent.AppendText("\nGIỚI THIỆU NHÓM THỰC HIỆN\n\n");

            // Kẻ đường gạch ngang
            rtbContent.SelectionAlignment = HorizontalAlignment.Center;
            rtbContent.SelectionFont = new Font("Segoe UI", 12, FontStyle.Regular);
            rtbContent.SelectionColor = Color.Black;
            rtbContent.AppendText("--------------------------------------------------\n\n");

            // --- 2. DANH SÁCH THÀNH VIÊN (NGANG HÀNG NHAU) ---
            rtbContent.SelectionAlignment = HorizontalAlignment.Left;

            // Gọi hàm thêm thành viên (Chỉ cần truyền Tên)
            ThemThanhVien("1. Đặng Yên Chí Tài");
            ThemThanhVien("2. Nguyễn Đức Trọng");
            ThemThanhVien("3. Nguyễn Lê Thúy Oanh");
            ThemThanhVien("4. Phạm Văn Hợp");
            ThemThanhVien("5. Trương Anh Tuấn");

            // --- 3. MỤC TIÊU ĐỀ TÀI ---
            rtbContent.AppendText("\n\n");
            rtbContent.SelectionAlignment = HorizontalAlignment.Center; // Căn giữa tiêu đề mục tiêu cho đẹp
            rtbContent.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
            rtbContent.AppendText("=== MỤC TIÊU ĐỀ TÀI ===\n");

            rtbContent.SelectionAlignment = HorizontalAlignment.Left; // Căn trái nội dung
            rtbContent.SelectionFont = new Font("Segoe UI", 11, FontStyle.Regular);
            rtbContent.AppendText("Xây dựng ứng dụng tối ưu hóa lộ trình giao hàng, giúp tiết kiệm chi phí và thời gian di chuyển cho doanh nghiệp vận tải dựa trên các thuật toán Lý thuyết đồ thị.");
        }

        private void ThemThanhVien(string ten)
        {
            // Thiết lập Font chữ: Segoe UI, Cỡ 12, In Đậm
            rtbContent.SelectionFont = new Font("Segoe UI", 13, FontStyle.Bold);
            rtbContent.SelectionColor = Color.Black;

            // Thêm tên và xuống dòng
            rtbContent.AppendText(ten + "\n");

            // Thêm một dòng khoảng cách nhỏ (tùy chọn)
            rtbContent.SelectionFont = new Font("Segoe UI", 6);
            rtbContent.AppendText("\n");
        }
    }
}