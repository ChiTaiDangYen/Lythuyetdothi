using System;
using System.Drawing;
using System.Windows.Forms;

namespace CuoiKy_LTDT
{
    public partial class fHuongDan : Form
    {
        public fHuongDan()
        {
            InitializeComponent();
        }

        private void fHuongDan_Load(object sender, EventArgs e)
        {
            rtbContent.Clear();

            // Tiêu đề
            rtbContent.SelectionAlignment = HorizontalAlignment.Center;
            rtbContent.SelectionFont = new Font("Segoe UI", 16, FontStyle.Bold);
            rtbContent.SelectionColor = Color.Green;
            rtbContent.AppendText("HƯỚNG DẪN SỬ DỤNG HỆ THỐNG\n\n");

            rtbContent.SelectionAlignment = HorizontalAlignment.Left;

            // --- BƯỚC 1 ---
            InBuoc("BƯỚC 1: NHẬP LIỆU ĐỊA ĐIỂM");
            ThemNoiDung("Nhập tên địa điểm vào ô tìm kiếm (VD: 'Chợ Bến Thành').");
            ThemNoiDung("Chọn loại địa điểm tương ứng:");
            ThemGhiChu("   [Màu Cam] Kho tổng");
            ThemGhiChu("   [Màu Xanh Lá] Cửa hàng");
            ThemGhiChu("   [Màu Xanh Dương] Khách hàng");
            ThemNoiDung("Bấm nút 'Thêm địa điểm' để đưa vào danh sách.");
            rtbContent.AppendText("\n");

            // --- BƯỚC 2 ---
            InBuoc("BƯỚC 2: CHỌN KỊCH BẢN GIAO HÀNG");
            ThemNoiDung("Kịch bản 1 (Từ Kho): Xe đi từ Kho -> Giao hết khách -> Quay về Kho.");
            ThemNoiDung("Kịch bản 2 (Từ Cửa hàng): Xe đi gom hàng tại các Cửa hàng trước -> Sau đó mới đi giao cho Khách hàng.");
            rtbContent.AppendText("\n");

            // --- BƯỚC 3 ---
            InBuoc("BƯỚC 3: TÍNH TOÁN & KẾT QUẢ");
            ThemNoiDung("Bấm nút 'Bắt đầu' để chạy thuật toán tối ưu.");
            ThemNoiDung("Xem lộ trình trực quan trên bản đồ và bảng chỉ dẫn chi tiết ở bên phải màn hình.");
        }

        // Hàm in tên Bước (In đậm, màu nền nhẹ nếu muốn)
        private void InBuoc(string text)
        {
            rtbContent.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
            rtbContent.SelectionColor = Color.DarkGreen;
            rtbContent.AppendText(text + "\n");
        }

        // Hàm in nội dung có dấu chấm tròn
        private void ThemNoiDung(string text)
        {
            rtbContent.SelectionFont = new Font("Segoe UI", 11, FontStyle.Regular);
            rtbContent.SelectionColor = Color.Black;
            rtbContent.SelectionIndent = 20;

            rtbContent.AppendText("•  " + text + "\n");

            rtbContent.SelectionIndent = 0;
        }

        // Hàm in ghi chú nhỏ (không có dấu chấm)
        private void ThemGhiChu(string text)
        {
            rtbContent.SelectionFont = new Font("Segoe UI", 10, FontStyle.Regular);
            rtbContent.SelectionColor = Color.DimGray;
            rtbContent.SelectionIndent = 35; // Thụt sâu hơn chút

            rtbContent.AppendText(text + "\n");

            rtbContent.SelectionIndent = 0;
        }
    }
}