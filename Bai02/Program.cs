using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;

namespace Bai02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap so n: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[] array = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap so nguyen duong thu " + (i + 1) + ": ");
                array[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Mang: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(array[i] + " ");
            }

            int tong = 0;   
            for (int i = 0; i < n; i++)
            {
                bool Songuyento = true;
                if (array[i] < 2)
                {
                    Songuyento = false;
                }
                else
                {
                    for (int j = 2; j <= Math.Sqrt(array[i]); j++)
                    {
                        if (array[i] % j == 0)
                        {
                            Songuyento = false;
                        }
                    }
                }
                if (Songuyento) 
                {
                    tong = tong + array[i];
                }
            }

            Console.WriteLine("\nTong cac so nguyen to: " + tong);
        }
    }
}