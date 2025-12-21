using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace CuoiKy_LTDT
{
    /* * ======================================================================================
     * MODULE M2: DỊCH VỤ TÍNH TOÁN KHOẢNG CÁCH
     * PHỤ TRÁCH CHÍNH: PHẠM VĂN HỢP (M2) - Xử lý Online API
     * HỖ TRỢ KỸ THUẬT: ĐẶNG YÊN CHÍ TÀI - Xử lý Offline Backup
     * * MÔ TẢ NHIỆM VỤ:
     * 1. Gọi API OSRM để lấy ma trận khoảng cách thực tế (Hợp).
     * 2. Tính toán công thức toán học (Haversine) khi mất mạng (Tài).
     * ======================================================================================
     */

    public class cDistanceService
    {
        private readonly HttpClient http;

        // [PHẦN CỦA HỢP] Constructor: Cấu hình HttpClient
        public cDistanceService(string key = "")
        {
            http = new HttpClient();

            // Cấu hình Timeout (10 giây) để app không bị treo nếu mạng quá lag
            http.Timeout = TimeSpan.FromSeconds(10);

            // [LƯU Ý CHO HỢP - CÂU HỎI THẦY HAY HỎI]
            // Hỏi: Tại sao phải thêm dòng User-Agent này?
            // Trả lời: Server OSRM miễn phí thường chặn các request từ code (bot). 
            // Dòng này giúp giả lập mình là trình duyệt Chrome để server cho phép kết nối.
            http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
        }

        // ========================================================================
        // 1. TÍNH TOÁN ONLINE MIỄN PHÍ DÙNG OSRM (PHẦN CỦA HỢP - M2)
        // ========================================================================

        // Hàm chính để lấy ma trận khoảng cách từ Server
        public async Task<double[,]> CalculateMatrixAsync(List<DiaDiem> listDiaDiem)
        {
            if (listDiaDiem == null || listDiaDiem.Count < 2) return null;

            try
            {
                // [HỢP] Bước 1: Tạo URL request theo chuẩn của OSRM
                // Endpoint: /table/v1/driving/{lng},{lat};{lng},{lat}...?annotations=distance
                StringBuilder urlBuilder = new StringBuilder("http://router.project-osrm.org/table/v1/driving/");

                for (int i = 0; i < listDiaDiem.Count; i++)
                {
                    var d = listDiaDiem[i];

                    // [LƯU Ý CHO HỢP] Quan trọng: Dùng CultureInfo.InvariantCulture
                    // Để ép kiểu số thực về dạng dấu chấm (10.5) thay vì dấu phẩy (10,5) -> API mới hiểu
                    string lng = d.Lng.ToString(CultureInfo.InvariantCulture);
                    string lat = d.Lat.ToString(CultureInfo.InvariantCulture);

                    // OSRM yêu cầu thứ tự: Longitude trước, Latitude sau
                    urlBuilder.Append($"{lng},{lat}");

                    // Ngăn cách các cặp tọa độ bằng dấu chấm phẩy
                    if (i < listDiaDiem.Count - 1)
                        urlBuilder.Append(";");
                }

                // annotations=distance: Chỉ lấy ma trận khoảng cách (bỏ qua thời gian để request nhẹ hơn)
                urlBuilder.Append("?annotations=distance");
                string url = urlBuilder.ToString();

                // [HỢP] Bước 2: Gửi yêu cầu GET lên Server
                var response = await http.GetAsync(url);

                // Nếu lỗi server (ví dụ 429 Too Many Requests hoặc 500), trả về null
                if (!response.IsSuccessStatusCode)
                    return null;

                string jsonString = await response.Content.ReadAsStringAsync();
                JObject json = JObject.Parse(jsonString);

                // Kiểm tra code phản hồi từ OSRM (phải là "Ok" mới đúng)
                if (json["code"]?.ToString() != "Ok") return null;

                // [HỢP] Bước 3: Gọi hàm Parse để chuyển JSON thành Ma trận
                return ParseMatrix(json["distances"]);
            }
            catch (Exception)
            {
                // [HỢP] Nếu gặp lỗi bất kỳ (mất mạng, timeout...) -> Trả về null
                // Để bên ngoài (fUI1) biết đường mà chuyển sang chế độ Offline của Tài
                return null;
            }
        }

        // [PHẦN CỦA HỢP] Hàm phụ trợ để đọc dữ liệu JSON
        private double[,] ParseMatrix(JToken token)
        {
            if (token == null) return null;

            // Convert JToken sang mảng mảng (jagged array)
            var arr = token.ToObject<double[][]>();
            int n = arr.Length;
            double[,] matrix = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    // OSRM trả về đơn vị mét.
                    // Nếu giá trị là 0 mà không phải đường chéo chính -> Nghĩa là không có đường đi -> Gán vô cực
                    if (arr[i][j] == 0 && i != j)
                        matrix[i, j] = double.MaxValue;
                    else
                        matrix[i, j] = arr[i][j];
                }
            }
            return matrix;
        }

        // ========================================================================
        // 2. TÍNH TOÁN OFFLINE - CÔNG THỨC HAVERSINE (PHẦN CỦA TÀI)
        // Mục đích: Dự phòng khi mất mạng, đảm bảo phần mềm không bao giờ chết.
        // ========================================================================

        // [TÀI] Hàm tạo ma trận dựa trên công thức toán học
        public double[,] CalculateHaversineMatrix(List<DiaDiem> list)
        {
            int n = list.Count;
            double[,] matrix = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                        matrix[i, j] = 0;
                    else
                        // Gọi hàm tính khoảng cách đường chim bay
                        matrix[i, j] = HaversineDistance(list[i].Lat, list[i].Lng, list[j].Lat, list[j].Lng);
                }
            }
            return matrix;
        }

        // [TÀI] Công thức Haversine (Tính khoảng cách giữa 2 điểm trên mặt cầu trái đất)
        private double HaversineDistance(double lat1, double lon1, double lat2, double lon2)
        {
            double R = 6371000; // Bán kính trái đất (mét)
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c; // Trả về mét
        }

        // [TÀI] Hàm đổi độ sang Radian
        private double ToRadians(double angle)
        {
            return Math.PI * angle / 180.0;
        }
    }
}