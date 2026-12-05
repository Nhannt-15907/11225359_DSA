using System;
using System.Collections.Generic;
using System.Text;

namespace _11225359_TH_DSA_4
{
    class Bai3_SapXep
    {
        private int[] arr;
        private int so_luong = 0;

        public void Nhap()
        {
            Console.Write("Nhập số lượng phần tử: ");
            string s = Console.ReadLine();
            if (int.TryParse(s, out int n) && n >= 0)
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

        public void Sap_xep_bubble_sort()
        {
            if (so_luong <= 1) return;

            for (int i = 0; i < so_luong - 1; i++)
            {
                for (int j = 0; j < so_luong - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        public void Hien_thi()
        {
            for (int i = 0; i < so_luong; i++)
            {
                Console.Write($"{arr[i]} ");
            }
            Console.WriteLine();
        }
    }
}
