using System;
using System.Collections.Generic;
using System.Text;

namespace _11225359_TH_DSA_3
{
    public class Node
    {
        public int Data;
        public Node Left;
        public Node Right;

        public Node(int data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }
    public class Binary_Tree
    {
        public Node Root;

        public Binary_Tree()
        {
            Root = null;
        }
        // Hàm hỗ trợ thêm nút vào cây 
        public void Insert(int data)
        {
            Root = InsertRec(Root, data);
        }
        private Node InsertRec(Node root, int data)
        {
            if (root == null) return new Node(data);
            if (data < root.Data) root.Left = InsertRec(root.Left, data);
            else if (data > root.Data) root.Right = InsertRec(root.Right, data);
            return root;
        }
        // Bài 1: Cài đặt thuật toán đếm số nút trên cây nhị phân
        public int Dem_So_Node()
        {
            return Dem_So_Node_Rec(Root);
        }
        private int Dem_So_Node_Rec(Node node)
        {
            if (node == null) return 0;
            return 1 + Dem_So_Node_Rec(node.Left) + Dem_So_Node_Rec(node.Right);
        }
        // Bài 2: Cài đặt thuật toán tính tổng giá trị các nút trên cây nhị phân
        public int Tinh_Tong_Node()
        {
            return Tinh_Tong_Node_Rec(Root);
        }
        private int Tinh_Tong_Node_Rec(Node node)
        {
            if (node == null) return 0;
            return node.Data + Tinh_Tong_Node_Rec(node.Left) + Tinh_Tong_Node_Rec(node.Right);
        }

        // Bài 3: Cài đặt thuật toán hiển thị giá trị các nút trên cây nhị phân (Duyệt trước NLR)
        public void Hien_Thi_Node()
        {
            Hien_Thi_Node_Rec(Root);
            Console.WriteLine();
        }
        private void Hien_Thi_Node_Rec(Node node)
        {
            if (node != null)
            {
                Console.Write(node.Data + " ");
                Hien_Thi_Node_Rec(node.Left);
                Hien_Thi_Node_Rec(node.Right);
            }
        }
        // Bài 4: Cài đặt thuật toán hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân
        public void Hien_Thi_Node_Chan()
        {
            Hien_Thi_Node_Chan_Rec(Root);
            Console.WriteLine();
        }
        private void Hien_Thi_Node_Chan_Rec(Node node)
        {
            if (node != null)
            {
                if (node.Data % 2 == 0) Console.Write(node.Data + " ");
                Hien_Thi_Node_Chan_Rec(node.Left);
                Hien_Thi_Node_Chan_Rec(node.Right);
            }
        }
        // Bài 5: Cài đặt thuật toán đếm giá trị các nút có giá trị chẵn trên cây nhị phân
        public int Dem_Node_Chan()
        {
            return Dem_Node_Chan_Rec(Root);
        }
        private int Dem_Node_Chan_Rec(Node node)
        {
            if (node == null) return 0;
            int count = (node.Data % 2 == 0) ? 1 : 0;
            return count + Dem_Node_Chan_Rec(node.Left) + Dem_Node_Chan_Rec(node.Right);
        }
        // Bài 6: Cài đặt thuật toán đếm số con của một nút trên cây nhị phân
        // Hàm này nhận vào giá trị của nút cần đếm số con
        public int Dem_So_Con(int data)
        {
            Node node = Tim_Node(Root, data);
            if (node == null) return -1; // Không tìm thấy nút

            int count = 0;
            if (node.Left != null) count++;
            if (node.Right != null) count++;
            return count;
        }
        // Hàm hỗ trợ tìm nút theo giá trị
        private Node Tim_Node(Node node, int data)
        {
            if (node == null) return null;
            if (node.Data == data) return node;

            Node leftResult = Tim_Node(node.Left, data);
            if (leftResult != null) return leftResult;
            return Tim_Node(node.Right, data);
        }
        // Bài 7: Cài đặt thuật toán hiển thị giá trị các nút trên cây con trái của cây nhị phân
        public void Hien_Thi_Cay_Con_Trai()
        {
            if (Root == null || Root.Left == null)
            {
                Console.WriteLine("Cây con trái rỗng!");
                return;
            }
            // Cây con trái bắt đầu từ Root.Left, ta có thể duyệt nó như một cây bình thường
            Hien_Thi_Node_Rec(Root.Left);
            Console.WriteLine();
        }
        // Bài tập 8: Cài đặt thuật toán duyệt cây nhị phân theo các thứ tự
        public void Duyet_NLR() { Console.Write("Duyệt trước (NLR): "); Duyet_NLR_Rec(Root); Console.WriteLine(); }
        private void Duyet_NLR_Rec(Node node)
        {
            if (node != null) { Console.Write(node.Data + " "); Duyet_NLR_Rec(node.Left); Duyet_NLR_Rec(node.Right); }
        }

        public void Duyet_LNR() { Console.Write("Duyệt giữa (LNR): "); Duyet_LNR_Rec(Root); Console.WriteLine(); }
        private void Duyet_LNR_Rec(Node node)
        {
            if (node != null) { Duyet_LNR_Rec(node.Left); Console.Write(node.Data + " "); Duyet_LNR_Rec(node.Right); }
        }

        public void Duyet_LRN() { Console.Write("Duyệt sau (LRN): "); Duyet_LRN_Rec(Root); Console.WriteLine(); }
        private void Duyet_LRN_Rec(Node node)
        {
            if (node != null) { Duyet_LRN_Rec(node.Left); Duyet_LRN_Rec(node.Right); Console.Write(node.Data + " "); }
        }
        // Bài 3 cuối sách: Viết hàm Count(t) trả về tổng số nút của cây
        public int Count(Node T)
        {
            if (T == null) return 0; 
            return 1 + Count(T.Left) + Count(T.Right); 
        }
        // Bài 5 cuối sách: Viết hàm Sum(T) tính tổng info của toàn bộ nút
        public int Sum(Node T)
        {
            if (T == null) return 0; // Điều kiện dừng
            return T.Data + Sum(T.Left) + Sum(T.Right); // Bước đệ quy
        }

    }
}
