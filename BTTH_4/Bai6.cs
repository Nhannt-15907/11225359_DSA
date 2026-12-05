using System;
using System.Collections.Generic;
using System.Text;

namespace _11225359_TH_DSA_4
{
    class Node_SV
    {
        public SinhVien Data;
        public Node_SV Left;
        public Node_SV Right;

        public Node_SV(SinhVien sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }

    class Cay_BST_SV
    {
        public Node_SV Root;

        public Cay_BST_SV()
        {
            Root = null;
        }

        public void Insert(SinhVien sv)
        {
            Root = Insert_rec(Root, sv);
        }

        private Node_SV Insert_rec(Node_SV node, SinhVien sv)
        {
            if (node == null)
            {
                return new Node_SV(sv);
            }

            int cmp = string.Compare(sv.Ma_sv, node.Data.Ma_sv, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
            {
                node.Left = Insert_rec(node.Left, sv);
            }
            else if (cmp > 0)
            {
                node.Right = Insert_rec(node.Right, sv);
            }

            return node;
        }

        public SinhVien Tim_kiem_theo_ma(string ma_sv)
        {
            ma_sv = ma_sv.Trim();
            Node_SV cur = Root;

            while (cur != null)
            {
                int cmp = string.Compare(ma_sv, cur.Data.Ma_sv, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0)
                {
                    return cur.Data;
                }
                else if (cmp < 0)
                {
                    cur = cur.Left;
                }
                else
                {
                    cur = cur.Right;
                }
            }

            return null;
        }

        public void Duyet_LNR()
        {
            Duyet_LNR_rec(Root);
        }

        private void Duyet_LNR_rec(Node_SV node)
        {
            if (node != null)
            {
                Duyet_LNR_rec(node.Left);
                node.Data.Hien_thi();
                Duyet_LNR_rec(node.Right);
            }
        }
    }

    class Bai6 : Bai4
    {
        private Cay_BST_SV cay_bst = new Cay_BST_SV();

        public void In_sv_diem_lon_hon_7()
        {
            bool co_sv = false;
            int n = 0;
            while (true)
            {
                try
                {
                    Hien_thi_ds();
                    break;
                }
                catch
                {
                    break;
                }
            }
            Xay_dung_cay_BST();
            In_diem_lon_hon_7_rec(cay_bst.Root, ref co_sv);
            if (!co_sv)
            {
                Console.WriteLine("Không có sinh viên nào có Điểm TB > 7.");
            }
        }

        private void In_diem_lon_hon_7_rec(Node_SV node, ref bool co_sv)
        {
            if (node != null)
            {
                In_diem_lon_hon_7_rec(node.Left, ref co_sv);
                if (node.Data.Diem_tb > 7)
                {
                    node.Data.Hien_thi();
                    co_sv = true;
                }
                In_diem_lon_hon_7_rec(node.Right, ref co_sv);
            }
        }

        public void Xay_dung_cay_BST()
        {
            cay_bst = new Cay_BST_SV();
        }

        public void Them_sv_va_cay(SinhVien sv)
        {
            Them_SV(sv);
            cay_bst.Insert(sv);
        }

        public void Nhap_ds_va_cay()
        {
            Console.Write("Nhập số lượng sinh viên: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
            {
                cay_bst = new Cay_BST_SV();
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"--- Sinh viên thứ {i + 1} ---");
                    SinhVien sv = new SinhVien();
                    sv.Nhap_SV();
                    Them_sv_va_cay(sv);
                }
            }
            else
            {
                Console.WriteLine("Số lượng sinh viên không hợp lệ!");
            }
        }

        public void In_diem_tb_tren_7()
        {
            bool co_sv = false;
            In_diem_lon_hon_7_rec(cay_bst.Root, ref co_sv);
            if (!co_sv)
            {
                Console.WriteLine("Không có sinh viên nào có Điểm TB > 7.");
            }
        }

        public void Hien_thi_cay_LNR()
        {
            cay_bst.Duyet_LNR();
        }

        public void Tim_sv_trong_cay(string ma_sv)
        {
            SinhVien kq = cay_bst.Tim_kiem_theo_ma(ma_sv);
            if (kq != null)
            {
                Console.WriteLine("Tìm thấy sinh viên:");
                kq.Hien_thi();
            }
            else
            {
                Console.WriteLine($"Không tìm thấy sinh viên có mã: {ma_sv}");
            }
        }
    }
}
