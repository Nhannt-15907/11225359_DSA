using System.Text;

namespace _11225359_TH_DSA_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            // Test bài 3: Sắp xếp dãy số nguyên
            Bai3_SapXep bai3 = new Bai3_SapXep();
            bai3.Nhap();
            Console.WriteLine("Dãy số ban đầu:");
            bai3.Hien_thi();
            bai3.Sap_xep_bubble_sort();
            Console.WriteLine("Dãy số sau khi sắp xếp tăng dần (Bubble Sort):");
            bai3.Hien_thi();

            // Test bài 4: Quản lý sinh viên (Sắp xếp)
            Bai4 bai4 = new Bai4();
            bai4.Nhap();
            Console.WriteLine("Danh sách sinh viên vừa nhập:");
            bai4.Hien_thi_ds();
            Console.WriteLine("Sắp xếp theo Tên (alphabet):");
            bai4.Sap_xep_theo_ten();
            Console.WriteLine("Sắp xếp theo Mã SV (tăng dần):");
            bai4.Sap_xep_theo_ma_sv();
            Console.WriteLine("Sắp xếp theo Điểm TB (giảm dần):");
            bai4.Sap_xep_theo_diem_tb();

            // Test bài 5: Tìm kiếm trong dãy số nguyên
            Bai5_TimKiem bai5 = new Bai5_TimKiem();
            bai5.Nhap();
            Console.Write("Dãy số: ");
            bai5.Hien_thi();
            Console.Write("Nhập giá trị X cần tìm: ");
            if (int.TryParse(Console.ReadLine(), out int x))
            {
                int posLinear = bai5.Linear_search(x);
                Console.WriteLine(posLinear != -1
                    ? $"Linear Search: Tìm thấy {x} tại vị trí {posLinear}"
                    : $"Linear Search: Không tìm thấy {x}");

                int posBinary = bai5.Binary_search(x);
                if (posBinary != -1)
                {
                    Console.WriteLine($"Binary Search: Tìm thấy {x} tại vị trí {posBinary}");
                }
            }

            // Test bài 6: Quản lý sinh viên (Tìm kiếm + Cây nhị phân BST)
            Bai6 bai6 = new Bai6();
            bai6.Nhap_ds_va_cay();
            Console.WriteLine("Danh sách sinh viên có Điểm TB > 7:");
            bai6.In_diem_tb_tren_7();
            Console.WriteLine("Duyệt cây BST theo thứ tự LNR (tăng dần theo Mã SV):");
            bai6.Hien_thi_cay_LNR();
            Console.Write("Nhập Mã SV cần tìm trong cây BST: ");
            string maCanTim = Console.ReadLine();
            bai6.Tim_sv_trong_cay(maCanTim);
        }
    }
}

