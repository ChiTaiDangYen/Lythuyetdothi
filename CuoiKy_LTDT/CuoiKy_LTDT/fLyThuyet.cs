using System;
using System.Drawing;
using System.Windows.Forms;

namespace CuoiKy_LTDT
{
    public partial class fLyThuyet : Form
    {
        public fLyThuyet()
        {
            InitializeComponent();
        }

        private void fLyThuyet_Load(object sender, EventArgs e)
        {
            // Reset lại trang trắng
            rtbContent.Clear();

            // Tiêu đề lớn
            rtbContent.SelectionAlignment = HorizontalAlignment.Center;
            rtbContent.SelectionFont = new Font("Segoe UI", 16, FontStyle.Bold);
            rtbContent.SelectionColor = Color.DarkRed;
            rtbContent.AppendText("CƠ SỞ LÝ THUYẾT & ỨNG DỤNG\n\n");

            // Trả về căn trái
            rtbContent.SelectionAlignment = HorizontalAlignment.Left;

            // --- PHẦN 1 ---
            InTieuDeMuc("1. Lý thuyết Đồ thị (Graph Theory):");
            ThemGachDauDong("Hệ thống mô hình hóa bản đồ dưới dạng đồ thị vô hướng G = (V, E).");
            ThemDauCong("Tập đỉnh (V): Tương ứng với các địa điểm (Kho, Cửa hàng, Khách hàng).");
            ThemDauCong("Tập cạnh (E): Tương ứng với các tuyến đường nối giữa các địa điểm.");
            rtbContent.AppendText("\n");

            // --- PHẦN 2 ---
            InTieuDeMuc("2. Bài toán Người du lịch (TSP) & Chu trình Hamilton:");
            ThemGachDauDong("Mục tiêu là tìm chu trình Hamilton: đi qua tất cả các đỉnh đúng một lần và quay về nơi xuất phát.");
            ThemGachDauDong("Trong ứng dụng này, ta tìm chu trình có tổng trọng số (khoảng cách) là nhỏ nhất.");
            rtbContent.AppendText("\n");

            // --- PHẦN 3 ---
            InTieuDeMuc("3. Giải thuật áp dụng:");
            ThemGachDauDong("Nearest Neighbor (Tham lam): Dùng tư tưởng duyệt cây để luôn chọn điểm gần nhất tiếp theo.");
            ThemGachDauDong("2-Opt Optimization: Kỹ thuật hoán vị cạnh để loại bỏ các điểm cắt chéo, giúp đường đi mượt mà và ngắn hơn.");
        }

        // Hàm in tiêu đề mục (In đậm)
        private void InTieuDeMuc(string text)
        {
            rtbContent.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
            rtbContent.SelectionColor = Color.Black;
            rtbContent.AppendText(text + "\n");
        }

        // Hàm in dòng gạch đầu dòng (Chấm tròn •)
        private void ThemGachDauDong(string text)
        {
            // Chỉnh Font thường cho dấu chấm
            rtbContent.SelectionFont = new Font("Segoe UI", 11, FontStyle.Regular);
            rtbContent.SelectionColor = Color.Black;
            rtbContent.SelectionIndent = 20; // Thụt lề cả đoạn
            rtbContent.SelectionHangingIndent = -20; // Dòng đầu thụt lại

            rtbContent.AppendText("•  " + text + "\n");

            // Reset thụt lề
            rtbContent.SelectionIndent = 0;
            rtbContent.SelectionHangingIndent = 0;
        }

        // Hàm in dấu cộng nhỏ (+) cho ý phụ
        private void ThemDauCong(string text)
        {
            rtbContent.SelectionFont = new Font("Segoe UI", 11, FontStyle.Italic); // Chữ nghiêng nhẹ
            rtbContent.SelectionColor = Color.FromArgb(64, 64, 64); // Màu xám đậm
            rtbContent.SelectionIndent = 40;

            rtbContent.AppendText("+ " + text + "\n");

            rtbContent.SelectionIndent = 0;
        }
    }
}