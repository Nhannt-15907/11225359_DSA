using System;
using System.Collections.Generic;
using System.Text;

namespace _11225359_TH_DSA_4
{
    class SinhVien
    {
        private string ma_sv;
        private string ten;
        private string ngay_sinh;
        private string que_quan;
        private string lop;
        private double diem_tb;
        public string Ma_sv
        {
            get { return ma_sv; }
            set
            {
                value = value.Trim();
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Mã sinh viên không được để trống!");
                }
                ma_sv = value;
            }
        }

        public string Ten
        {
            get { return ten; }
            set
            {
                value = value.Trim();
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Tên sinh viên không được để trống!");
                }
                ten = value;
            }
        }

        public string Ngay_sinh
        {
            get { return ngay_sinh; }
            set
            {
                value = value.Trim();
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Ngày sinh không được để trống!");
                }
                ngay_sinh = value;
            }
        }

        public string Que_quan
        {
            get { return que_quan; }
            set
            {
                value = value.Trim();
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Quê quán không được để trống!");
                }
                que_quan = value;
            }
        }

        public string Lop
        {
            get { return lop; }
            set
            {
                value = value.Trim();
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Lớp không được để trống!");
                }
                lop = value;
            }
        }

        public double Diem_tb
        {
            get { return diem_tb; }
            set
            {
                if (value < 0 || value > 10)
                {
                    throw new Exception("Điểm TB phải nằm trong khoảng từ 0 đến 10!");
                }
                diem_tb = value;
            }
        }

        public void Nhap_SV()
        {
            while (true)
            {
                try
                {
                    Console.Write("Mã sinh viên: ");
                    Ma_sv = Console.ReadLine();

                    Console.Write("Tên sinh viên: ");
                    Ten = Console.ReadLine();

                    Console.Write("Ngày sinh: ");
                    Ngay_sinh = Console.ReadLine();

                    Console.Write("Quê quán: ");
                    Que_quan = Console.ReadLine();

                    Console.Write("Lớp: ");
                    Lop = Console.ReadLine();

                    Console.Write("Điểm TB: ");
                    if (!double.TryParse(Console.ReadLine(), out double diem))
                    {
                        throw new Exception("Điểm TB phải là số hợp lệ!");
                    }
                    Diem_tb = diem;

                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public void Hien_thi()
        {
            Console.WriteLine($"{ma_sv} | {ten} | {ngay_sinh} | {que_quan} | {lop} | {diem_tb}");
        }
    }

    class Bai4
    {
        private SinhVien[] ds_sv;
        private int so_luong_sv = 0;

        public void Them_SV(SinhVien sv)
        {
            if (ds_sv == null)
            {
                ds_sv = new SinhVien[5];
            }
            else if (so_luong_sv >= ds_sv.Length)
            {
                int pt_so = ds_sv.Length + 5;
                SinhVien[] dsn = new SinhVien[pt_so];
                for (int i = 0; i < ds_sv.Length; i++)
                {
                    dsn[i] = ds_sv[i];
                }
                ds_sv = dsn;
            }

            ds_sv[so_luong_sv] = sv;
            so_luong_sv++;
        }

        public void Nhap()
        {
            Console.Write("Nhập số lượng sinh viên: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
            {
                so_luong_sv = 0;
                ds_sv = new SinhVien[n > 0 ? n : 5];

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"--- Sinh viên thứ {i + 1} ---");
                    SinhVien sv = new SinhVien();
                    sv.Nhap_SV();
                    Them_SV(sv);
                }
            }
            else
            {
                Console.WriteLine("Số lượng sinh viên không hợp lệ!");
            }
        }

        public void Hien_thi_ds()
        {
            for (int i = 0; i < so_luong_sv; i++)
            {
                ds_sv[i].Hien_thi();
            }
        }

        private SinhVien[] Sao_chep_mang()
        {
            SinhVien[] temp = new SinhVien[so_luong_sv];
            for (int i = 0; i < so_luong_sv; i++)
            {
                temp[i] = ds_sv[i];
            }
            return temp;
        }

        private void In_mang_tam(SinhVien[] temp)
        {
            for (int i = 0; i < so_luong_sv; i++)
            {
                temp[i].Hien_thi();
            }
        }

        // Sắp xếp theo Ten (alphabet tăng dần)
        public void Sap_xep_theo_ten()
        {
            SinhVien[] temp = Sao_chep_mang();
            for (int i = 0; i < so_luong_sv - 1; i++)
            {
                for (int j = i + 1; j < so_luong_sv; j++)
                {
                    if (string.Compare(temp[i].Ten, temp[j].Ten, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        SinhVien t = temp[i];
                        temp[i] = temp[j];
                        temp[j] = t;
                    }
                }
            }
            In_mang_tam(temp);
        }

        // Sắp xếp theo MaSV (tăng dần)
        public void Sap_xep_theo_ma_sv()
        {
            SinhVien[] temp = Sao_chep_mang();
            for (int i = 0; i < so_luong_sv - 1; i++)
            {
                for (int j = i + 1; j < so_luong_sv; j++)
                {
                    if (string.Compare(temp[i].Ma_sv, temp[j].Ma_sv, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        SinhVien t = temp[i];
                        temp[i] = temp[j];
                        temp[j] = t;
                    }
                }
            }
            In_mang_tam(temp);
        }

        // Sắp xếp theo DiemTB (giảm dần)
        public void Sap_xep_theo_diem_tb()
        {
            SinhVien[] temp = Sao_chep_mang();
            for (int i = 0; i < so_luong_sv - 1; i++)
            {
                for (int j = i + 1; j < so_luong_sv; j++)
                {
                    if (temp[i].Diem_tb < temp[j].Diem_tb)
                    {
                        SinhVien t = temp[i];
                        temp[i] = temp[j];
                        temp[j] = t;
                    }
                }
            }
            In_mang_tam(temp);
        }
    }
}
