using System;
using System.Collections.Generic;
using System.Diagnostics; // Dùng để bấm giờ
using System.IO;
using System.Text;

namespace AlgorithmBenchmark
{
    class Program
    {
        // =========================================================
        // HÀM SINH DỮ LIỆU GIẢ (MOCK DATA GENERATOR)
        // =========================================================
        static void GenerateMockData(string filePath, int count)
        {
            Console.WriteLine($"\nĐang khởi tạo {count} từ vựng ngẫu nhiên...");

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                Random rnd = new Random();
                // Danh sách các âm tiết để ghép thành từ giả (cho giống tiếng Anh)
                string[] consonants = { "b", "c", "d", "f", "g", "h", "j", "k", "l", "m", "n", "p", "r", "s", "t", "v", "w", "z" };
                string[] vowels = { "a", "e", "i", "o", "u", "y" };

                for (int i = 0; i < count; i++)
                {
                    // 1. Tạo từ tiếng Anh giả (độ dài 5-8 ký tự)
                    string word = "";
                    int len = rnd.Next(2, 5); // Số cặp âm tiết

                    // Viết hoa chữ cái đầu
                    word += consonants[rnd.Next(consonants.Length)].ToUpper();
                    word += vowels[rnd.Next(vowels.Length)];

                    for (int j = 0; j < len; j++)
                    {
                        word += consonants[rnd.Next(consonants.Length)];
                        word += vowels[rnd.Next(vowels.Length)];
                    }

                    // 2. Tạo nghĩa tiếng Việt giả
                    string meaning = $"Nghĩa của từ {word}";

                    // 3. Ghi vào file (Format: Key,Value)
                    writer.WriteLine($"{word},{meaning}");
                }
            }
            Console.WriteLine($"-> Đã tạo xong file '{filePath}' với {count} dòng.");
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("==========================================================");
            Console.WriteLine("      BENCHMARK: QUICKSORT vs BUBBLESORT vs SELECTION SORT");
            Console.WriteLine("      (Chạy trên toàn bộ dữ liệu)");
            Console.WriteLine("==========================================================");

            // Đường dẫn file (Bạn sửa lại đường dẫn theo ý muốn)
            string path = "data_test_1000.csv";

            // --- TỰ ĐỘNG SINH DATA NẾU CHƯA CÓ ---
            if (!File.Exists(path))
            {
                Console.WriteLine("Không tìm thấy file data. Tạo mới dữ liệu test...");
                // TẠO 1000 TỪ Ở ĐÂY
                GenerateMockData(path, 1000);
            }

            // ĐỌC FILE
            Console.WriteLine($"\nĐang đọc toàn bộ dữ liệu từ: {path}...");
            List<string> rawData = LoadData(path);

            if (rawData.Count == 0)
            {
                Console.WriteLine("File rỗng hoặc không đọc được dữ liệu.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"-> Đã tải thành công: {rawData.Count:N0} từ.");

            // TẠO 2 BẢN SAO DỮ LIỆU (Để 2 thuật toán chạy độc lập)

            long totalTicks1 = 0;
            int loop = 1;

            Console.WriteLine("==========================================================");
            Console.WriteLine("BẮT ĐẦU TÍNH THỜI GIAN...");
            Console.WriteLine("==========================================================");

            // --- CHẠY QUICK SORT ---
            Console.WriteLine($"1. Đang chạy QuickSort (O(N log N)) trên {rawData.Count:N0} từ... ");
            Stopwatch sw = new Stopwatch();
            for (int i = 0; i < loop; i++)
            {
                List<string> listForQuick = new List<string>(rawData);
                sw.Start();
                QuickSort(listForQuick, 0, listForQuick.Count - 1);
                sw.Stop();
                totalTicks1 += sw.ElapsedTicks;
                sw.Reset();
            }
            double quickavgtime = (double)totalTicks1 / loop / Stopwatch.Frequency * 1000;
            Console.WriteLine($"Thời gian chạy: {quickavgtime} ms");

            long totalTicks2 = 0;
            // --- CHẠY BUBBLE SORT ---
            Console.WriteLine($"2. Đang chạy BubbleSort (O(N^2)) trên {rawData.Count:N0} từ...");
            for (int i = 0; i < loop; i++)
            {
                List<string> listForBubble = new List<string>(rawData);
                sw.Start();
                BubbleSort(listForBubble);
                sw.Stop();
                totalTicks2 += sw.ElapsedTicks;
                sw.Reset();
            }
            double bbavgtime = (double)totalTicks2 / loop / Stopwatch.Frequency * 1000;
            Console.WriteLine($"Thời gian chạy: {bbavgtime} ms");

            long totalTicks3 = 0;
            // --- CHẠY SELECTION SORT ---
            Console.WriteLine($"3. Đang chạy SelectionSort (O(N^2)) trên {rawData.Count:N0} từ...");
            for (int i = 0; i < loop; i++)
            {
                List<string> listForSelection = new List<string>(rawData);
                sw.Start();
                SelectionSort(listForSelection);
                sw.Stop();
                totalTicks3 += sw.ElapsedTicks;
                sw.Reset();
            }
            double seavgtime = (double) totalTicks3 / loop / Stopwatch.Frequency * 1000;
            Console.WriteLine($"Thời gian chạy: {seavgtime} ms");

            // --- 5. KẾT LUẬN ---
            Console.WriteLine("\n==============================================");
            Console.WriteLine("      KẾT QUẢ CUỐI CÙNG");
            Console.WriteLine("==============================================");
            Console.WriteLine($"Số lượng từ xử lý : {rawData.Count:N0} từ");
            Console.WriteLine($"QuickSort Time    : {quickavgtime} ms");
            Console.WriteLine($"BubbleSort Time   : {bbavgtime} ms");
            Console.WriteLine($"SelectionSort Time: {seavgtime} ms");
        }

        // ==========================================
        // HÀM HỖ TRỢ ĐỌC FILE
        // ==========================================
        static List<string> LoadData(string filePath)
        {
            List<string> list = new List<string>();
            try
            {
                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length > 0 && !string.IsNullOrWhiteSpace(parts[0]))
                    {
                        list.Add(parts[0].Trim());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi đọc file: " + ex.Message);
            }
            return list;
        }

        // ==========================================
        // THUẬT TOÁN 1: QUICK SORT (A-Z)
        // ==========================================
        static void QuickSort(List<string> list, int left, int right)
        {
            if (left < right)
            {
                int pivotIndex = Partition(list, left, right);
                QuickSort(list, left, pivotIndex - 1);
                QuickSort(list, pivotIndex + 1, right);
            }
        }

        static int Partition(List<string> list, int left, int right)
        {
            string pivot = list[right];
            int i = left - 1;
            for (int j = left; j < right; j++)
            {
                if (string.Compare(list[j], pivot, StringComparison.OrdinalIgnoreCase) <= 0)
                {
                    i++;
                    string temp = list[i];
                    list[i] = list[j];
                    list[j] = temp;
                }
            }
            string temp2 = list[i + 1];
            list[i + 1] = list[right];
            list[right] = temp2;
            return i + 1;
        }

        // ==========================================
        // THUẬT TOÁN 2: BUBBLE SORT (A-Z) - THỦ CÔNG
        // ==========================================
        static void BubbleSort(List<string> list)
        {
            int n = list.Count;
            // Vòng lặp lớn
            for (int i = 0; i < n - 1; i++)
            {
                // Vòng lặp con
                for (int j = 0; j < n - i - 1; j++)
                {
                    // So sánh: Nếu từ trước > từ sau thì đổi chỗ
                    if (string.Compare(list[j], list[j + 1], StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        string temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        // =========================================================
        // THUẬT TOÁN 3: SELECTION SORT (Sắp xếp Chọn)
        // Độ phức tạp: O(N^2) - Giống BubbleSort nhưng ít hoán đổi hơn
        // =========================================================
        static void SelectionSort(List<string> list)
        {
            int n = list.Count;
            // Duyệt qua từng vị trí
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i; // Giả sử vị trí hiện tại là nhỏ nhất

                // Tìm phần tử nhỏ nhất trong phần còn lại
                for (int j = i + 1; j < n; j++)
                {
                    if (string.Compare(list[j], list[minIndex], StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        minIndex = j;
                    }
                }

                // Nếu tìm thấy phần tử nhỏ hơn thì đổi chỗ
                if (minIndex != i)
                {
                    string temp = list[i];
                    list[i] = list[minIndex];
                    list[minIndex] = temp;
                }
            }
        }
    }
}