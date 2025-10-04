using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;

namespace Bai04
{
    class Program
    {
        static bool Namnhuan(int nam)
        {
            if ((nam % 4 == 0 && nam % 100 != 0) || (nam % 400 == 0))
            {
                return true;
            }
            return false;
        }
        static int Ngaytrongthang(int thang, int nam)
        {
            switch (thang)
            {
                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;
                case 2:
                    return (Namnhuan(nam)) ? 29 : 28;
                default:
                    return 31;
            }
        }
        static bool KtNgay(int thang , int nam)
        {
            if (nam < 1) return false;
            if (thang < 1 || thang > 12) return false;
            return true;
        }
        static void Main(string[] args)
        {
            Console.Write("Nhap thang: ");
            int thang = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap nam: ");
            int nam = Convert.ToInt32(Console.ReadLine());
            if (KtNgay(thang, nam))
            {
                Console.WriteLine("So ngay trong thang: " + Ngaytrongthang(thang, nam));
            }
            else
            {
                Console.WriteLine("Ngay khong hop le!");
            }
        }
    }
}