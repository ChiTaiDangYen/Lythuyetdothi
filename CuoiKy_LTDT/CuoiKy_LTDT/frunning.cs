using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;

namespace CuoiKy_LTDT
{
    /* * ======================================================================================
     * MODULE M5: HIỂN THỊ KẾT QUẢ & BẢN ĐỒ
     * NGƯỜI PHỤ TRÁCH: TRƯƠNG ANH TUẤN
     * * MÔ TẢ NHIỆM VỤ:
     * 1. Nhận danh sách lộ trình đã tính toán từ Tài (M3).
     * 2. Vẽ các điểm (Marker) và đường nối (Route) lên bản đồ GMap.
     * 3. Hiển thị bảng chi tiết các bước đi (DataGridView).
     * ======================================================================================
     */

    public partial class frunning : Form
    {
        // Các biến nhận dữ liệu từ Form cha (fUI1)
        private readonly List<DiaDiem> _danhSachGoc;
        private readonly List<int> _thuTuDi; // Danh sách chỉ số (index) thứ tự đi
        private readonly bool _cheDoOffline; // Cờ kiểm tra xem có đang chạy Offline không

        // [TUẤN] Constructor nhận dữ liệu đầu vào
        public frunning(List<DiaDiem> ds, List<int> thuTu, bool isOffline)
        {
            InitializeComponent();
            _danhSachGoc = ds;
            _thuTuDi = thuTu;
            _cheDoOffline = isOffline;
        }

        private void frunning_Load(object sender, EventArgs e)
        {
            // [TUẤN] Bước 1: Cấu hình bản đồ (Zoom, Provider...)
            KhoiTaoBanDo();

            // [TUẤN] Bước 2: Vẽ đường đi và lấy về tổng quãng đường
            double totalKm = VeLoTrinhChiTiet();

            // [TUẤN] Bước 3: Hiển thị danh sách text bên tay phải
            HienThiDanhSachLoTrinh(totalKm);
        }

        // ========================================================================
        // PHẦN 1: XỬ LÝ HIỂN THỊ DANH SÁCH (GRID VIEW) - DO TUẤN CODE
        // ========================================================================
        private void HienThiDanhSachLoTrinh(double totalKm)
        {
            // Cập nhật Label trạng thái (Báo cho người dùng biết đang chạy mode nào)
            string mode = _cheDoOffline ? "OFFLINE (Đường chim bay)" : "ONLINE (Chính xác)";
            lblStatus.Text = $"CHẾ ĐỘ: {mode}\nTổng quãng đường: {totalKm:F2} km\nSố điểm dừng: {_thuTuDi.Count}";
            lblStatus.ForeColor = _cheDoOffline ? Color.Red : Color.DarkGreen;

            // Cấu hình các cột cho DataGridView (Nếu chưa có thì thêm mới)
            if (dgvLoTrinh.Columns.Count == 0)
            {
                dgvLoTrinh.Columns.Add("STT", "STT");
                dgvLoTrinh.Columns.Add("Ten", "Tên Địa Điểm");
                dgvLoTrinh.Columns.Add("Loai", "Loại");

                // Chỉnh độ rộng cột cho đẹp
                dgvLoTrinh.Columns[0].Width = 40;
                dgvLoTrinh.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvLoTrinh.Columns[2].Width = 80;
            }

            dgvLoTrinh.Rows.Clear();

            // [TUẤN] Vòng lặp quan trọng: Duyệt qua danh sách thứ tự đi để đổ dữ liệu
            for (int i = 0; i < _thuTuDi.Count; i++)
            {
                int indexGoc = _thuTuDi[i]; // Lấy index thực tế trong danh sách gốc
                DiaDiem diem = _danhSachGoc[indexGoc];

                // Thêm một dòng mới vào bảng
                int rowIndex = dgvLoTrinh.Rows.Add();
                DataGridViewRow row = dgvLoTrinh.Rows[rowIndex];

                row.Cells[0].Value = i + 1; // Số thứ tự (1, 2, 3...)
                row.Cells[1].Value = diem.Ten;

                // [TUẤN] Xử lý màu sắc cho từng loại địa điểm để dễ nhìn
                switch (diem.Loai)
                {
                    case LoaiDiaDiem.Kho:
                        row.Cells[2].Value = "KHO";
                        row.DefaultCellStyle.BackColor = Color.Orange;
                        row.DefaultCellStyle.ForeColor = Color.White;
                        break;
                    case LoaiDiaDiem.CuaHang:
                        row.Cells[2].Value = "Cửa Hàng";
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        break;
                    case LoaiDiaDiem.KhachHang:
                        row.Cells[2].Value = "Khách";
                        row.DefaultCellStyle.BackColor = Color.White;
                        break;
                }

                // Điểm xuất phát thì in đậm
                if (i == 0)
                {
                    row.Cells[1].Style.Font = new Font(dgvLoTrinh.Font, FontStyle.Bold);
                    row.Cells[1].Value += " (BẮT ĐẦU)";
                }
            }
        }

        // ========================================================================
        // PHẦN 2: XỬ LÝ BẢN ĐỒ (GMAP.NET) - DO TUẤN CODE
        // ========================================================================
        private void KhoiTaoBanDo()
        {
            // Sử dụng bản đồ OpenStreetMap
            gMapControl1.MapProvider = GMapProviders.OpenStreetMap;
            GMaps.Instance.Mode = AccessMode.ServerAndCache; // Cho phép lưu cache để chạy nhanh hơn
            gMapControl1.MinZoom = 5;
            gMapControl1.MaxZoom = 20;
            gMapControl1.Zoom = 13;
            gMapControl1.ShowCenter = false;       // Ẩn dấu thập đỏ ở giữa
            gMapControl1.DragButton = MouseButtons.Left; // Dùng chuột trái để kéo map
        }

        // [TUẤN] Hàm vẽ marker và đường nối
        private double VeLoTrinhChiTiet()
        {
            if (_danhSachGoc == null || _thuTuDi == null || _thuTuDi.Count == 0) return 0;

            // Xóa các lớp vẽ cũ (nếu có)
            gMapControl1.Overlays.Clear();
            GMapOverlay overlayRoute = new GMapOverlay("route");    // Lớp chứa đường đi
            GMapOverlay overlayMarkers = new GMapOverlay("markers"); // Lớp chứa điểm marker

            double totalDistanceKM = 0;

            // --- A. VẼ CÁC ĐIỂM MARKER ---
            for (int i = 0; i < _thuTuDi.Count; i++)
            {
                int indexHienTai = _thuTuDi[i];
                DiaDiem diem = _danhSachGoc[indexHienTai];
                PointLatLng p = new PointLatLng(diem.Lat, diem.Lng);

                // Chọn màu marker tương ứng với loại địa điểm (Logic giống DataGridView)
                GMarkerGoogleType kieuMarker = GMarkerGoogleType.blue_dot;
                if (diem.Loai == LoaiDiaDiem.Kho) kieuMarker = GMarkerGoogleType.orange_dot;
                else if (diem.Loai == LoaiDiaDiem.CuaHang) kieuMarker = GMarkerGoogleType.green_dot;

                if (i == 0) kieuMarker = GMarkerGoogleType.purple_dot; // Điểm bắt đầu màu tím

                GMarkerGoogle m = new GMarkerGoogle(p, kieuMarker);

                // Tooltip: Rê chuột vào sẽ thấy tên địa điểm
                m.ToolTipText = $"BƯỚC {i + 1}: {diem.Ten}";
                m.ToolTipMode = MarkerTooltipMode.OnMouseOver;

                overlayMarkers.Markers.Add(m);
            }

            // --- B. VẼ ĐƯỜNG NỐI GIỮA CÁC ĐIỂM ---
            for (int i = 0; i < _thuTuDi.Count - 1; i++)
            {
                // Lấy 2 điểm liên tiếp nhau trong lộ trình
                int idx1 = _thuTuDi[i];
                int idx2 = _thuTuDi[i + 1];
                DiaDiem d1 = _danhSachGoc[idx1];
                DiaDiem d2 = _danhSachGoc[idx2];
                PointLatLng p1 = new PointLatLng(d1.Lat, d1.Lng);
                PointLatLng p2 = new PointLatLng(d2.Lat, d2.Lng);

                MapRoute route = null;

                // Nếu đang Online -> Gọi hàm có sẵn của GMap để tìm đường thực tế
                if (!_cheDoOffline)
                {
                    try { route = GMapProviders.OpenStreetMap.GetRoute(p1, p2, false, false, 15); }
                    catch { route = null; }
                }

                if (route != null)
                {
                    // Vẽ đường đi thực tế (uốn lượn theo đường phố)
                    GMapRoute r = new GMapRoute(route.Points, $"Chặng {i}");

                    // Nếu đích đến là Cửa hàng -> Vẽ màu Xanh, Khách -> Vẽ màu Đỏ (cho trực quan)
                    r.Stroke = (d2.Loai == LoaiDiaDiem.CuaHang) ? new Pen(Color.Green, 3) : new Pen(Color.Red, 3);
                    overlayRoute.Routes.Add(r);
                    totalDistanceKM += route.Distance;
                }
                else
                {
                    // [TUẤN] Chế độ Offline hoặc lỗi mạng: Vẽ đường thẳng (nét đứt)
                    GMapRoute r = new GMapRoute(new List<PointLatLng> { p1, p2 }, "Line");
                    Pen penOffline = new Pen(Color.Gray, 2) { DashStyle = DashStyle.Dash };
                    r.Stroke = penOffline;
                    overlayRoute.Routes.Add(r);

                    // Tính khoảng cách đường chim bay (dùng hàm có sẵn của GMap)
                    totalDistanceKM += GMapProviders.EmptyProvider.Projection.GetDistance(p1, p2);
                }
            }

            // Thêm các lớp vẽ vào bản đồ
            gMapControl1.Overlays.Add(overlayRoute);
            gMapControl1.Overlays.Add(overlayMarkers);

            // [TUẤN] Tự động zoom bản đồ sao cho thấy hết tất cả các điểm
            gMapControl1.ZoomAndCenterMarkers("markers");

            return totalDistanceKM;
        }

        // [TUẤN] Sự kiện tương tác: Bấm vào dòng trong bảng -> Camera bản đồ bay tới điểm đó
        private void dgvLoTrinh_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLoTrinh.SelectedRows.Count > 0)
            {
                // Lấy số thứ tự từ cột đầu tiên
                int stt = Convert.ToInt32(dgvLoTrinh.SelectedRows[0].Cells[0].Value);
                int indexTrongList = stt - 1;

                if (indexTrongList >= 0 && indexTrongList < _thuTuDi.Count)
                {
                    int realIndex = _thuTuDi[indexTrongList];
                    DiaDiem d = _danhSachGoc[realIndex];

                    // Di chuyển camera bản đồ
                    gMapControl1.Position = new PointLatLng(d.Lat, d.Lng);
                    gMapControl1.Zoom = 16; // Zoom gần vào để xem chi tiết
                }
            }
        }
    }
}