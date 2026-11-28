namespace _11225359_TH_DSA_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Khởi tạo cây
            Binary_Tree tree = new Binary_Tree();
            // Thêm dữ liệu mẫu (Tạo một cây nhị phân tìm kiếm)
            // Cấu trúc cây:
            //        50
            //       /  \
            //     30    70
            //    /  \   / \
            //  20   40 60  80
            int[] arr = { 50, 30, 70, 20, 40, 60, 80 };
            foreach (var item in arr)
            {
                tree.Insert(item);
            }
            // Bài 1
            Console.WriteLine($"Bài 1: Số nút trên cây là: {tree.Dem_So_Node()}"); // Kỳ vọng: 7
            // Bài 2
            Console.WriteLine($"Bài 2: Tổng giá trị các nút là: {tree.Tinh_Tong_Node()}"); // Kỳ vọng: 350
            // Bài 3
            Console.Write("Bài 3: Hiển thị các nút (NLR): ");
            tree.Hien_Thi_Node();
            // Bài 4
            Console.Write("Bài 4: Hiển thị các nút CHẴN: ");
            tree.Hien_Thi_Node_Chan(); // Kỳ vọng: 50 30 70 20 40 60 80 (nếu có số chẵn)
            // Bài 5
            Console.WriteLine($"Bài 5: Số lượng nút có giá trị CHẴN là: {tree.Dem_Node_Chan()}");
            // Bài 6
            int nodeKiemTra = 30;
            Console.WriteLine($"Bài 6: Số con của nút {nodeKiemTra} là: {tree.Dem_So_Con(nodeKiemTra)}");
            // Bài 7
            Console.Write("Bài 7: Hiển thị các nút trên cây con trái: ");
            tree.Hien_Thi_Cay_Con_Trai();
            // Bài 8
            Console.WriteLine("Bài 8: Duyệt cây theo các thứ tự:");
            tree.Duyet_NLR();
            tree.Duyet_LNR();
            tree.Duyet_LRN();
            Console.ReadLine();
        }
    }
}
