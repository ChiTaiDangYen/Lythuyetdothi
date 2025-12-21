using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System.Net.Http;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Linq;
using System.Drawing;

namespace CuoiKy_LTDT
{
    /* * ======================================================================================
     * MODULE M1: GIAO DIỆN NHẬP LIỆU & QUẢN LÝ DANH SÁCH
     * NGƯỜI PHỤ TRÁCH CHÍNH: NGUYỄN ĐỨC TRỌNG (M1)
     * TÍCH HỢP HỆ THỐNG: TÀI (Nút Bắt đầu)
     * * MÔ TẢ NHIỆM VỤ:
     * 1. Trọng: Xử lý tìm kiếm địa chỉ (API), thêm/xóa địa điểm, xử lý sự kiện UI (Radio/Combo).
     * 2. Tài: Viết logic nút "Bắt đầu" để gọi M2, M3 tính toán và chuyển dữ liệu sang M5.
     * ======================================================================================
     */

    public partial class fUI1 : Form
    {
        // --- 1. CẤU HÌNH PLACEHOLDER CHO TEXTBOX (PHẦN UI CỦA TRỌNG) ---
        private const int EM_SETCUEBANNER = 0x1501;
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        // --- 2. KHAI BÁO SERVICE & BIẾN TOÀN CỤC ---
        // [TRỌNG] Gọi Service M4 để quản lý dữ liệu nền
        private readonly cDiaDiemService _dataService = new cDiaDiemService();

        private GMapOverlay _overlayMarkers;
        private readonly List<GMarkerGoogle> _listMapMarkers = new List<GMarkerGoogle>();
        private GMarkerGoogle _markerStartPoint;

        public fUI1()
        {
            InitializeComponent();
            KhoiTaoBanDo();
        }

        // [TRỌNG] Sự kiện Load Form: Cấu hình ban đầu
        private void fUI1_Load(object sender, EventArgs e)
        {
            KhoiTaoBanDo();
            SendMessage(txtDiaChi.Handle, EM_SETCUEBANNER, (IntPtr)1, "Nhập địa chỉ (VD: Bitexco)...");
            cboDiemXuatPhat.Items.Clear();

            // Đăng ký sự kiện
            radCheDoTuKho.CheckedChanged += SuKienDoiCheDoGiaoHang;
            radCheDoTuCuaHang.CheckedChanged += SuKienDoiCheDoGiaoHang;

            // Mặc định chọn chế độ từ Kho
            radCheDoTuKho.Checked = true;
        }

        // [TRỌNG] Cấu hình bản đồ GMap (Input Map)
        private void KhoiTaoBanDo()
        {
            try
            {
                gMapControl.MapProvider = GMap.NET.MapProviders.OpenStreetMapProvider.Instance;

                GMaps.Instance.Mode = AccessMode.ServerAndCache;

                gMapControl.Position = new PointLatLng(10.762622, 106.660172);
                gMapControl.MinZoom = 5;
                gMapControl.MaxZoom = 20;
                gMapControl.Zoom = 13;
                gMapControl.ShowCenter = false;
                gMapControl.DragButton = MouseButtons.Left;

                if (_overlayMarkers == null)
                {
                    _overlayMarkers = new GMapOverlay("markers");
                    gMapControl.Overlays.Add(_overlayMarkers);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo bản đồ: " + ex.Message);
            }
        }

        // [TRỌNG] Hàm gọi API Nominatim để tìm kiếm địa chỉ từ text
        private async Task<Tuple<string, PointLatLng>> TimKiemDiaChiAsync(string keyword)
        {
            using (var client = new HttpClient())
            {
                // Thêm User-Agent để không bị chặn request
                client.DefaultRequestHeaders.UserAgent.ParseAdd("CuoiKy_LTDT/1.0");
                try
                {
                    string url = $"https://nominatim.openstreetmap.org/search?format=json&q={Uri.EscapeDataString(keyword)}";
                    var json = await client.GetStringAsync(url);
                    dynamic results = JsonConvert.DeserializeObject(json);

                    if (results.Count == 0) return null;

                    var item = results[0];
                    string name = item.display_name;
                    double lat = (double)item.lat;
                    double lon = (double)item.lon;

                    return new Tuple<string, PointLatLng>(name, new PointLatLng(lat, lon));
                }
                catch { return null; }
            }
        }

        // [TRỌNG] Xử lý sự kiện bấm nút "Thêm địa điểm"
        private async void btnThemDiaDiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtDiaChi.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ!", "Thông báo");
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            var ketQua = await TimKiemDiaChiAsync(tuKhoa);
            this.Cursor = Cursors.Default;

            if (ketQua == null)
            {
                MessageBox.Show("Không tìm thấy địa điểm! Hãy thử nhập cụ thể hơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenDayDu = ketQua.Item1;
            PointLatLng toaDo = ketQua.Item2;

            DialogResult xacNhan = MessageBox.Show(
                $"Hệ thống tìm thấy:\n\n{tenDayDu}\n\nĐây có phải địa điểm bạn muốn thêm?",
                "Xác nhận địa chỉ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.No) return;

            // [TRỌNG] Xác định loại địa điểm dựa trên RadioButton đang chọn
            LoaiDiaDiem loai = LoaiDiaDiem.KhachHang;
            GMarkerGoogleType mauMarker = GMarkerGoogleType.blue_dot;

            if (radKho.Checked)
            {
                loai = LoaiDiaDiem.Kho;
                mauMarker = GMarkerGoogleType.orange_dot;
            }
            else if (radCuaHang.Checked)
            {
                loai = LoaiDiaDiem.CuaHang;
                mauMarker = GMarkerGoogleType.green_dot;
            }

            // [TRỌNG] Gọi Service M4 để lưu dữ liệu
            _dataService.ThemDiaDiem(tenDayDu, toaDo, loai);
            VeMarker(toaDo, mauMarker, tenDayDu);
            CapNhatListBox();

            // Logic tự động chọn vào ComboBox nếu phù hợp chế độ
            if ((loai == LoaiDiaDiem.Kho && radCheDoTuKho.Checked) ||
                (loai == LoaiDiaDiem.CuaHang && radCheDoTuCuaHang.Checked))
            {
                CapNhatComboBoxDiemXuatPhat();
                cboDiemXuatPhat.SelectedItem = tenDayDu;
            }

            gMapControl.Position = toaDo;
            txtDiaChi.Text = "";
            txtDiaChi.Focus();
        }

        private void VeMarker(PointLatLng p, GMarkerGoogleType type, string tooltip)
        {
            var m = new GMarkerGoogle(p, type);
            m.ToolTipText = tooltip;
            m.ToolTipMode = MarkerTooltipMode.OnMouseOver;
            _overlayMarkers.Markers.Add(m);
            _listMapMarkers.Add(m);
        }

        // [TRỌNG] Sự kiện khi đổi chế độ giao hàng (Từ Kho <-> Từ Cửa Hàng)
        private void SuKienDoiCheDoGiaoHang(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.Checked)
            {
                // Reset điểm xuất phát khi đổi chế độ
                _dataService.SetDiemXuatPhat(null);
                if (_markerStartPoint != null)
                {
                    _overlayMarkers.Markers.Remove(_markerStartPoint);
                    _markerStartPoint = null;
                }
                CapNhatComboBoxDiemXuatPhat();
            }
        }

        // [TRỌNG] Hàm lọc danh sách để đổ vào ComboBox chọn điểm xuất phát
        private void CapNhatComboBoxDiemXuatPhat()
        {
            cboDiemXuatPhat.Items.Clear();
            cboDiemXuatPhat.Text = "";

            LoaiDiaDiem loaiCanLoc;
            if (radCheDoTuKho.Checked) loaiCanLoc = LoaiDiaDiem.Kho;
            else loaiCanLoc = LoaiDiaDiem.CuaHang;

            // Gọi hàm lọc từ Service M4
            var danhSachLoc = _dataService.LayDanhSachTheoLoai(loaiCanLoc);

            foreach (var item in danhSachLoc)
            {
                cboDiemXuatPhat.Items.Add(item.Ten);
            }

            if (cboDiemXuatPhat.Items.Count > 0)
                cboDiemXuatPhat.SelectedIndex = 0;
        }

        // [TRỌNG] Sự kiện khi người dùng chọn điểm xuất phát trong ComboBox
        private void cboDiemXuatPhat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDiemXuatPhat.SelectedIndex < 0) return;

            string tenDiem = cboDiemXuatPhat.SelectedItem.ToString();
            var diem = _dataService.DanhSach.FirstOrDefault(x => x.Ten == tenDiem);

            if (diem != null)
            {
                _dataService.SetDiemXuatPhat(diem);

                if (_markerStartPoint != null) _overlayMarkers.Markers.Remove(_markerStartPoint);

                _markerStartPoint = new GMarkerGoogle(diem.ToaDo, GMarkerGoogleType.red_dot);
                _markerStartPoint.ToolTipText = "ĐIỂM XUẤT PHÁT:\n" + diem.Ten;
                _markerStartPoint.ToolTipMode = MarkerTooltipMode.Always;
                _overlayMarkers.Markers.Add(_markerStartPoint);

                gMapControl.Position = diem.ToaDo;
            }
        }

        // [TRỌNG] Các chức năng Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            int index = lstDanhSach.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo");
                return;
            }

            _dataService.XoaTheoIndex(index);

            if (index < _listMapMarkers.Count)
            {
                _overlayMarkers.Markers.Remove(_listMapMarkers[index]);
                _listMapMarkers.RemoveAt(index);
            }

            CapNhatListBox();
            CapNhatComboBoxDiemXuatPhat();
        }

        private void btnXoaTatCa_Click(object sender, EventArgs e)
        {
            _dataService.XoaTatCa();
            _overlayMarkers.Markers.Clear();
            _listMapMarkers.Clear();
            _markerStartPoint = null;

            CapNhatListBox();
            CapNhatComboBoxDiemXuatPhat();
        }

        private void CapNhatListBox()
        {
            lstDanhSach.Items.Clear();
            foreach (var item in _dataService.DanhSach)
            {
                lstDanhSach.Items.Add(item.ToString());
            }
        }

        // ======================================================================================
        // PHẦN LOGIC TÍCH HỢP HỆ THỐNG - DO TÀI PHỤ TRÁCH
        // (Đây là nơi ráp nối các module M2, M3, M5 lại với nhau)
        // ======================================================================================
        private async void btnBatDau_Click(object sender, EventArgs e)
        {
            // [TRỌNG] Kiểm tra validation cơ bản
            if (_dataService.DanhSach.Count < 2)
            {
                MessageBox.Show("Cần ít nhất 2 địa điểm để tính toán lộ trình!", "Thiếu dữ liệu");
                return;
            }

            if (_dataService.DiemXuatPhat == null)
            {
                MessageBox.Show("Vui lòng chọn Điểm xuất phát (Kho hoặc Cửa hàng)!", "Thiếu dữ liệu");
                return;
            }

            // --- [TÀI] BẮT ĐẦU QUY TRÌNH XỬ LÝ CHÍNH ---

            // Bước 1: Chuẩn bị dữ liệu đầu vào
            List<DiaDiem> dsHienTai = _dataService.DanhSach.ToList();
            int startIndex = dsHienTai.IndexOf(_dataService.DiemXuatPhat);

            // Bước 2: Gọi Service M2 (cDistanceService) để lấy ma trận khoảng cách
            cDistanceService distService = new cDistanceService("");
            this.Cursor = Cursors.WaitCursor;

            // [TÀI] Gọi API OSRM
            double[,] matrix = await distService.CalculateMatrixAsync(dsHienTai);

            // [TÀI] Biến cờ hiệu để báo cho Form kết quả biết có phải đang chạy Offline không
            bool isOfflineMode = false;

            // [TÀI] Xử lý sự cố: Nếu API trả về null (lỗi mạng/server) -> Chuyển sang chế độ Offline
            if (matrix == null)
            {
                this.Cursor = Cursors.Default;
                DialogResult dialog = MessageBox.Show(
                    "Không thể kết nối đến máy chủ bản đồ (hoặc mất mạng).\n\n" +
                    "Bạn có muốn chuyển sang chế độ TÍNH TOÁN OFFLINE (đường chim bay) không?",
                    "Lỗi kết nối",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dialog == DialogResult.Yes)
                {
                    // [TÀI] Gọi hàm tính Haversine dự phòng từ Service M2
                    matrix = distService.CalculateHaversineMatrix(dsHienTai);
                    isOfflineMode = true; // Bật cờ Offline
                }
                else
                {
                    return; // Người dùng hủy bỏ
                }
            }

            // Bước 3: Gọi Service M3 (cTSPService) để tính toán lộ trình
            cTSPService tspService = new cTSPService();
            List<int> routeIndices = new List<int>();

            // [TÀI] Phân luồng xử lý theo kịch bản người dùng chọn
            if (radCheDoTuKho.Checked)
            {
                // Kịch bản 1: Xuất phát từ Kho -> Đi hết -> Về Kho
                routeIndices = tspService.SolveTSP_FromWarehouse(matrix, startIndex);

                // [TÀI] Chạy thêm thuật toán 2-Opt để tối ưu đường đi
                routeIndices = tspService.OptimizeRoute(routeIndices, matrix);
            }
            else
            {
                // Kịch bản 2: Gom hàng (Cửa hàng) -> Giao hàng (Khách)
                // Lọc danh sách chỉ số (Index) cho từng loại
                List<int> listCuaHangIdx = new List<int>();
                List<int> listKhachHangIdx = new List<int>();

                for (int i = 0; i < dsHienTai.Count; i++)
                {
                    if (dsHienTai[i].Loai == LoaiDiaDiem.CuaHang) listCuaHangIdx.Add(i);
                    else if (dsHienTai[i].Loai == LoaiDiaDiem.KhachHang) listKhachHangIdx.Add(i);
                }

                // [TÀI] Gọi hàm xử lý kịch bản phức tạp từ Service M3
                routeIndices = tspService.SolveTSP_FromStore(matrix, startIndex, listCuaHangIdx, listKhachHangIdx);

                // [TÀI] Tối ưu hóa 2-Opt riêng cho từng chặng (Gom hàng & Giao hàng)
                List<int> phanCuaHang = new List<int>();
                List<int> phanKhachHang = new List<int>();
                bool dangGomHang = true;

                // Tách lộ trình ra để tối ưu
                foreach (int idx in routeIndices)
                {
                    if (dsHienTai[idx].Loai == LoaiDiaDiem.CuaHang)
                    {
                        if (dangGomHang) phanCuaHang.Add(idx);
                        else phanKhachHang.Add(idx);
                    }
                    else
                    {
                        dangGomHang = false;
                        phanKhachHang.Add(idx);
                    }
                }

                if (phanCuaHang.Count > 2) phanCuaHang = tspService.OptimizeRoute(phanCuaHang, matrix);
                if (phanKhachHang.Count > 2) phanKhachHang = tspService.OptimizeRoute(phanKhachHang, matrix);

                // Ghép lại
                routeIndices.Clear();
                routeIndices.AddRange(phanCuaHang);
                routeIndices.AddRange(phanKhachHang);
            }

            this.Cursor = Cursors.Default;

            // Bước 4: Chuyển dữ liệu sang Form Hiển thị (M5 - frunning)
            // [TÀI] Truyền biến isOfflineMode sang để bên kia biết cách vẽ (đường thẳng hay đường phố)
            frunning fRun = new frunning(dsHienTai, routeIndices, isOfflineMode);
            this.Hide();
            fRun.ShowDialog();
            this.Show();
        }
    }
}