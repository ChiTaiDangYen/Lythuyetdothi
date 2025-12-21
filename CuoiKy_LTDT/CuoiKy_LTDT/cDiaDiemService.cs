using System.Collections.Generic;
using System.Linq;
using GMap.NET;

namespace CuoiKy_LTDT
{
    /* * ======================================================================================
     * MODULE M4: DỮ LIỆU NỀN & QUẢN LÝ DANH SÁCH ĐỊA ĐIỂM
     * NGƯỜI PHỤ TRÁCH: NGUYỄN ĐỨC TRỌNG
     * * MÔ TẢ NHIỆM VỤ:
     * 1. Định nghĩa cấu trúc dữ liệu chuẩn (Enum, Class) cho cả nhóm dùng chung.
     * 2. Quản lý danh sách địa điểm (Thêm, Xóa).
     * 3. Cung cấp các hàm LỌC (Filter) dữ liệu để M1 (Giao diện) và M3 (Thuật toán) gọi sử dụng.
     * ======================================================================================
     */

    // [PHẦN CỦA TRỌNG] 1. Định nghĩa Enum để phân loại địa điểm thay vì dùng số 0,1,2 khó nhớ
    public enum LoaiDiaDiem
    {
        KhachHang,  // 0: Điểm nhận hàng (Khách)
        Kho,        // 1: Kho tổng (Nơi xuất phát kịch bản 1)
        CuaHang     // 2: Cửa hàng vệ tinh (Nơi gom hàng kịch bản 2)
    }

    // [PHẦN CỦA TRỌNG] 2. Class đại diện cho một địa điểm (Object Model)
    public class DiaDiem
    {
        public string Ten { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public LoaiDiaDiem Loai { get; set; } // Dùng Enum vừa định nghĩa ở trên

        // Hàm tiện ích: Trả về tọa độ dạng GMap PointLatLng để M5 (Tuấn) dễ vẽ lên bản đồ
        public PointLatLng ToaDo => new PointLatLng(Lat, Lng);

        // Hàm tiện ích: Quy định cách hiển thị tên trong ListBox của M1 (Giao diện)
        public override string ToString()
        {
            string tag = "";
            switch (Loai)
            {
                case LoaiDiaDiem.Kho: tag = "[KHO TỔNG] "; break;
                case LoaiDiaDiem.CuaHang: tag = "[CỬA HÀNG] "; break;
                default: tag = "[KHÁCH] "; break;
            }
            return $"{tag}{Ten}";
        }
    }

    // [PHẦN CỦA TRỌNG] 3. Service quản lý toàn bộ dữ liệu (Data Logic)
    public class cDiaDiemService
    {
        // Biến Private: Danh sách chính chứa tất cả địa điểm đã nhập
        private readonly List<DiaDiem> _danhSach = new List<DiaDiem>();

        // Property Public: Chỉ đọc (ReadOnly) để bảo vệ dữ liệu, không cho các module khác sửa bậy
        public IReadOnlyList<DiaDiem> DanhSach => _danhSach.AsReadOnly();

        // Biến lưu trữ điểm xuất phát được chọn (để M3 biết thuật toán bắt đầu từ đâu)
        public DiaDiem DiemXuatPhat { get; private set; }

        // --- NHÓM HÀM THÊM / XÓA (CRUD) DO TRỌNG XÂY DỰNG ---

        // Hàm thêm địa điểm (Input: Tên, vĩ độ, kinh độ, loại)
        public DiaDiem ThemDiaDiem(string ten, double lat, double lng, LoaiDiaDiem loai)
        {
            var dd = new DiaDiem { Ten = ten, Lat = lat, Lng = lng, Loai = loai };
            _danhSach.Add(dd);
            return dd;
        }

        // Hàm quá tải (Overload): Thêm địa điểm dùng object PointLatLng trực tiếp
        public DiaDiem ThemDiaDiem(string ten, PointLatLng toaDo, LoaiDiaDiem loai)
        {
            return ThemDiaDiem(ten, toaDo.Lat, toaDo.Lng, loai);
        }

        // Hàm thiết lập điểm bắt đầu hành trình (được gọi từ ComboBox bên giao diện M1)
        public void SetDiemXuatPhat(DiaDiem dd)
        {
            DiemXuatPhat = dd;
        }

        // Hàm xóa địa điểm theo chỉ số (được gọi khi bấm nút Xóa)
        public void XoaTheoIndex(int index)
        {
            if (index >= 0 && index < _danhSach.Count)
            {
                // Logic an toàn: Nếu xóa đúng cái đang được chọn làm xuất phát thì phải reset biến DiemXuatPhat
                if (DiemXuatPhat == _danhSach[index])
                {
                    DiemXuatPhat = null;
                }

                _danhSach.RemoveAt(index);
            }
        }

        // Hàm xóa sạch dữ liệu (Nút Reset)
        public void XoaTatCa()
        {
            _danhSach.Clear();
            DiemXuatPhat = null;
        }

        // --- NHÓM HÀM LỌC DỮ LIỆU (QUERY) - QUAN TRỌNG ---
        // (Trọng viết phần này để hỗ trợ Tài/Oanh lấy dữ liệu nhanh mà không cần for-loop thủ công)

        // Hàm 1: Lấy danh sách nguồn cung cấp (Kho hoặc Cửa hàng) để đổ vào ComboBox
        public List<DiaDiem> LayDanhSachNguonCungCap(bool layTuKho)
        {
            if (layTuKho)
                return _danhSach.Where(x => x.Loai == LoaiDiaDiem.Kho).ToList();
            else
                return _danhSach.Where(x => x.Loai == LoaiDiaDiem.CuaHang).ToList();
        }

        // Hàm 2: Lấy danh sách chung theo loại bất kỳ
        public List<DiaDiem> LayDanhSachTheoLoai(LoaiDiaDiem loaiCanLay)
        {
            return _danhSach.Where(x => x.Loai == loaiCanLay).ToList();
        }

        // Hàm 3: Lấy toàn bộ các cửa hàng (Phục vụ thuật toán đi gom hàng của M3)
        public List<DiaDiem> LayTatCaCuaHang()
        {
            return _danhSach.Where(x => x.Loai == LoaiDiaDiem.CuaHang).ToList();
        }

        // Hàm 4: Lấy toàn bộ khách hàng cần giao (Phục vụ thuật toán đi giao hàng của M3)
        public List<DiaDiem> LayTatCaKhachHang()
        {
            return _danhSach.Where(x => x.Loai == LoaiDiaDiem.KhachHang).ToList();
        }
    }
}