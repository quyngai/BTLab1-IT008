using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Bai01
{
    class Program
    {
        static int TongCacSoLe(int[] a , int n)
        {
            int tong = 0;
            for (int i = 0; i < n; i++)
            {
                if (a[i] % 2 != 0)
                {
                    tong += a[i];
                }
            }
            return tong;
        }
        static int DemSoNgTo(int[] a, int n)
        {
            int dem = 0;
            for (int i = 0; i < n; i++)
            {
                bool SoNgTo = true;
                if (a[i] < 2)
                {
                    SoNgTo = false;
                }
                else
                {
                    for (int j = 2;j <= Math.Sqrt(a[i]); j++)
                    {
                        if (a[i] % j != 0)
                        {
                            SoNgTo = false;
                        }
                    }
                }
                if (SoNgTo)
                {
                    dem++;
                }
            }
            return dem;
        }

        static int SoChinhPhMin(int[] a, int n)
        {
            int Minnum = int.MaxValue;
            for (int i = 0; i < n; i++)
            {
                int SCP = (int)Math.Sqrt(a[i]);
                if (SCP * SCP == a[i])
                {
                    if (a[i] < Minnum)
                    {
                        Minnum = a[i];
                    }
                }
            }
            return (Minnum == int.MaxValue) ? -1 : Minnum;
        }

        static void Main(string[] args)
        {
            Random rnd = new Random();
            Console.Write("Nhap so nguyen n: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] array = new int[n];

            for (int i = 0; i < n; i++)
            {
                array[i] = rnd.Next(1 , 10);
            }
            for (int i = 0; i < n; i++)
            {
                Console.Write(array[i] + " ");
            }

            int choice;
            do
            {
                Console.WriteLine("\nCHUONG TRINH");
                Console.WriteLine("1.Tong cac so le trong mang");
                Console.WriteLine("2.Dem so nguyen to trong mang");
                Console.WriteLine("3.Tim so chinh phuong nho nhat");
                Console.WriteLine("0.Thoat");
                Console.Write("Nhap lua chon: ");
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Vui long nhap dung lua chon");
                }
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Tong cac so le: " + TongCacSoLe(array, n));
                        break;
                    case 2:
                        Console.WriteLine("So luong so nguyen to trong mang: " + DemSoNgTo(array, n));
                        break;
                    case 3:
                        Console.WriteLine("So chinh phuong nho nha: " + SoChinhPhMin(array, n));
                        break;
                    case 0:
                        Console.WriteLine("Da thoat khoi chuong trinh");
                        break;
                    default: 
                        Console.WriteLine("Lua chon khong hop le");
                        break;
                }
            } while (choice != 0);
            

        }
    }
}