using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;

namespace Bai05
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
        static bool KtNgay(int ngay, int thang, int nam)
        {
            if (nam < 1) return false;
            if (thang < 1 || thang > 12) return false;
            if (ngay < 1 || ngay > Ngaytrongthang(thang, nam)) return false;
            return true;
        }
        static void Main(string[] args)
        {
            Console.Write("Nhap ngay: ");
            int ngay = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap thang: ");
            int thang = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap nam: ");
            int nam = Convert.ToInt32(Console.ReadLine());
            if (KtNgay(ngay, thang, nam))
            {
                DateTime sth = new DateTime(nam, thang, ngay);
                string thu = "";
                switch (sth.DayOfWeek)
                {
                    case DayOfWeek.Sunday:
                        thu = "Chu nhat";
                        break;
                    case DayOfWeek.Monday:
                        thu = "Thu hai";
                        break;
                    case DayOfWeek.Tuesday:
                        thu = "Thu ba";
                        break;
                    case DayOfWeek.Wednesday:
                        thu = "Thu tu";
                        break;
                    case DayOfWeek.Thursday:
                        thu = "Thu nam";
                        break;
                    case DayOfWeek.Friday:
                        thu = "Thu sau";
                        break;
                    case DayOfWeek.Saturday:
                        thu = "Thu bay";
                        break;
                }
                Console.WriteLine("Thu trong tuan: " + thu);
            }
            else
            {
                Console.WriteLine("Ngay khong hop le!");
            }
            
        }
    }
}
