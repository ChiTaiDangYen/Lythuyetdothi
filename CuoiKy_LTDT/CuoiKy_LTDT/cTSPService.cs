using System;
using System.Collections.Generic;
using System.Linq;

namespace CuoiKy_LTDT
{
    /* * ======================================================================================
     * MODULE M3: THUẬT TOÁN TỐI ƯU LỘ TRÌNH (TSP)
     * THỰC HIỆN BỞI: 
     * 1. NGUYỄN LÊ THÚY OANH (M3) - Xử lý thuật toán cơ bản & Kịch bản Kho.
     * 2. ĐẶNG YÊN CHÍ TÀI (Hỗ trợ kỹ thuật) - Xử lý Kịch bản Gom hàng & Tối ưu 2-Opt.
     * ======================================================================================
     */

    public class cTSPService
    {
        // ========================================================================
        // PHẦN 1: CÁC HÀM CƠ BẢN DO NGUYỄN LÊ THÚY OANH (M3) PHỤ TRÁCH
        // ========================================================================

        // [OANH] Hàm tìm điểm gần nhất trong toàn bộ các điểm chưa thăm
        // Đây là thuật toán Nearest Neighbor (Tham lam) cơ bản
        private int FindNearest(int current, double[,] matrix, bool[] visited)
        {
            int n = matrix.GetLength(0);
            double min = double.MaxValue;
            int next = -1;

            for (int i = 0; i < n; i++)
            {
                // Chỉ xét những điểm chưa thăm
                if (!visited[i] && matrix[current, i] < min)
                {
                    min = matrix[current, i];
                    next = i;
                }
            }
            return next;
        }

        // [OANH] Kịch bản 1: Xuất phát từ Kho -> Đi hết các điểm -> Quay về Kho
        // Logic: Dùng hàm FindNearest ở trên để tìm điểm tiếp theo liên tục
        public List<int> SolveTSP_FromWarehouse(double[,] matrix, int startNode)
        {
            int n = matrix.GetLength(0);
            List<int> tour = new List<int> { startNode }; // Bắt đầu từ Kho

            bool[] visited = new bool[n];
            visited[startNode] = true;

            int current = startNode;

            // Vòng lặp tìm n-1 điểm còn lại
            for (int i = 1; i < n; i++)
            {
                int next = FindNearest(current, matrix, visited);
                if (next == -1) break; // Hết đường đi

                tour.Add(next);
                visited[next] = true;
                current = next;
            }

            // [OANH] Quan trọng: Sau khi đi hết thì phải quay về điểm xuất phát (Kho)
            tour.Add(startNode);
            return tour;
        }

        // ========================================================================
        // PHẦN 2: CÁC HÀM TỐI ƯU HÓA DO TÀI PHỤ TRÁCH
        // (Giải quyết vấn đề gom hàng và tối ưu đường đi)
        // ========================================================================

        // [TÀI] Hàm tìm điểm gần nhất NHƯNG chỉ tìm trong một danh sách chỉ định (Store hoặc Customer)
        // Hàm này fix lỗi logic: Tránh việc đang đi gom hàng lại chạy nhầm sang nhà khách
        private int FindNearestInList(int current, double[,] matrix, bool[] visited, List<int> candidateIndices)
        {
            double min = double.MaxValue;
            int next = -1;

            foreach (int i in candidateIndices)
            {
                // Chỉ xét điểm chưa thăm VÀ điểm đó phải nằm trong danh sách candidateIndices
                if (!visited[i] && matrix[current, i] < min)
                {
                    min = matrix[current, i];
                    next = i;
                }
            }
            return next;
        }

        // [TÀI] Kịch bản 2: Từ Cửa hàng -> Gom hết hàng (Store) -> Giao hết khách (Customer)
        public List<int> SolveTSP_FromStore(double[,] matrix, int startStoreIndex,
                                          List<int> cuaHangIndices, List<int> khachHangIndices)
        {
            List<int> result = new List<int>();

            // Giai đoạn 1: Đi gom hàng (Chỉ đi qua các điểm trong danh sách cuaHangIndices)
            List<int> gomHang = new List<int> { startStoreIndex };
            bool[] visited = new bool[matrix.GetLength(0)];
            visited[startStoreIndex] = true;
            int current = startStoreIndex;

            while (gomHang.Count < cuaHangIndices.Count)
            {
                // [TÀI] Gọi hàm tìm kiếm có lọc danh sách
                int next = FindNearestInList(current, matrix, visited, cuaHangIndices);

                if (next == -1) break;

                gomHang.Add(next);
                visited[next] = true;
                current = next;
            }

            // Giai đoạn 2: Đi giao hàng (Chỉ đi qua các điểm trong danh sách khachHangIndices)
            // Điểm bắt đầu giao hàng là cửa hàng cuối cùng vừa ghé thăm
            current = gomHang.Last();

            while (gomHang.Count + result.Count < cuaHangIndices.Count + khachHangIndices.Count)
            {
                // [TÀI] Tiếp tục tìm kiếm nhưng đổi sang danh sách Khách hàng
                int next = FindNearestInList(current, matrix, visited, khachHangIndices);

                if (next == -1) break;

                result.Add(next);
                visited[next] = true;
                current = next;
            }

            // [TÀI] Ghép 2 danh sách lại: Gom hàng xong -> Giao hàng
            gomHang.AddRange(result);
            return gomHang;
        }

        // [TÀI] Thuật toán 2-Opt (Local Search Optimization)
        // Chức năng: Tháo gỡ các đường chéo nhau để làm phẳng và rút ngắn lộ trình
        public List<int> OptimizeRoute(List<int> tour, double[,] matrix)
        {
            List<int> newTour = new List<int>(tour);
            int n = newTour.Count;
            bool improvement = true;

            // Lặp lại việc đảo cạnh cho đến khi không thể tối ưu hơn được nữa
            while (improvement)
            {
                improvement = false;
                for (int i = 1; i < n - 2; i++)
                {
                    for (int j = i + 1; j < n - 1; j++)
                    {
                        // Tính toán độ dài nếu giữ nguyên cạnh (i, i-1) và (j, j+1)
                        double currentDist = matrix[newTour[i - 1], newTour[i]] + matrix[newTour[j], newTour[j + 1]];

                        // Tính toán độ dài nếu đảo cạnh: nối (i-1, j) và (i, j+1)
                        double newDist = matrix[newTour[i - 1], newTour[j]] + matrix[newTour[i], newTour[j + 1]];

                        // Nếu đảo cạnh làm đường ngắn hơn -> Thực hiện đảo (Reverse đoạn giữa)
                        if (newDist < currentDist)
                        {
                            newTour.Reverse(i, j - i + 1);
                            improvement = true;
                        }
                    }
                }
            }
            return newTour;
        }
    }
}