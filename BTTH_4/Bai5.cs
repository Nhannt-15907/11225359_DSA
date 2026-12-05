using System;
using System.Collections.Generic;
using System.Text;

namespace _11225359_TH_DSA_4
{
    class Bai5_TimKiem
    {
        private int[] arr;
        private int so_luong = 0;
        public void Nhap()
        {
            Console.Write("Nhập số lượng phần tử: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
            {
                so_luong = 0;
                arr = new int[n > 0 ? n : 5];

                for (int i = 0; i < n; i++)
                {
                    while (true)
                    {
                        Console.Write($"Phần tử [{i}]: ");
                        string val = Console.ReadLine();
                        try
                        {
                            int so = int.Parse(val);
                            Them_so(so);
                            break;
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("Vui lòng nhập số nguyên hợp lệ!");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Số lượng phần tử phải là số nguyên không âm!");
            }
        }

        public void Them_so(int so)
        {
            if (arr == null)
            {
                arr = new int[5];
            }
            else if (so_luong >= arr.Length)
            {
                int[] dsn = new int[arr.Length + 5];
                for (int i = 0; i < arr.Length; i++)
                {
                    dsn[i] = arr[i];
                }
                arr = dsn;
            }

            arr[so_luong] = so;
            so_luong++;
        }

        public void Hien_thi()
        {
            for (int i = 0; i < so_luong; i++)
            {
                Console.Write($"{arr[i]} ");
            }
            Console.WriteLine();
        }

        // Linear Search: trả về chỉ số đầu tiên tìm thấy, hoặc -1 nếu không có
        public int Linear_search(int x)
        {
            for (int i = 0; i < so_luong; i++)
            {
                if (arr[i] == x)
                {
                    return i;
                }
            }
            return -1;
        }

        private bool Da_sap_xep_tang_dan()
        {
            for (int i = 0; i < so_luong - 1; i++)
            {
                if (arr[i] > arr[i + 1])
                {
                    return false;
                }
            }
            return true;
        }

        public int Binary_search(int x)
        {
            if (!Da_sap_xep_tang_dan())
            {
                Console.WriteLine("Mảng chưa được sắp xếp tăng dần nên không thể dùng Binary Search trực tiếp!");
                return -1;
            }
            int left = 0;
            int right = so_luong - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (arr[mid] == x)
                {
                    return mid;
                }
                else if (arr[mid] < x)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return -1;
        }
    }
}
