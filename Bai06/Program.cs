using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Dynamic;
using System.Linq;
using System.Text;

namespace Bai5
{
    class Program
    {
        static void XuatMaTran(int[,] matrix,int n,int m)
        {
            Console.WriteLine("Ma tran:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        static int TimMin(int[,] matrix, int n,int m)
        {
            int Minnum = matrix[0, 0];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < Minnum) Minnum = matrix[i, j];
                }
            }
            return Minnum;
        }
        static int TimMax(int[,] matrix, int n , int m)
        {
            int Maxnum = matrix[0, 0];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > Maxnum) Maxnum = matrix[i, j];

                }
            }
            return Maxnum;
        }

        static int DongMax(int[,] matrix , int n ,int m)
        {
            int Maxtong = 0;
            int Dong = 0;
            for (int i = 0; i < n; i++)
            {
                int tong = 0;
                for (int j = 0; j < m; j++)
                {
                    tong += matrix[i, j];
                }
                if (tong > Maxtong)
                {
                    Maxtong = tong;
                    Dong = i;
                }
            }
            return Dong;
        }

        static int TongSoKoNgTo(int[,] matrix , int n , int m)
        {
            int tong = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    bool SoNgTo = true;
                    if (matrix[i,j] < 2) SoNgTo = false;
                    else
                    {
                        for (int k = 2; k <= Math.Sqrt(matrix[i,j]); k++)
                        {
                            if (matrix[i,j] % k == 0) SoNgTo = false;
                        }
                    }
                    if (!SoNgTo)
                    {
                        tong += matrix[i,j];
                    }
                }
            }
            return tong;
        }

        static void XoaDong(int[,] matrix , int n , int m , int k)
        {
            int[,] newMatrix = new int[n, m];
            int newRow = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == k) continue;
                for (int j = 0; j < m; j++)
                {
                    newMatrix[newRow , j] = matrix[i,j];
                }
                newRow++;
            }

            XuatMaTran(newMatrix, newRow, m);
        }
        static void XoaCotMax(int[,] matrix , int n , int m)
        {
            int[,] newMatrix = new int[n, m - 1];
            int MaxNum = matrix[0, 0];
            int Cotcanxoa = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (MaxNum < matrix[i, j])
                    {
                        MaxNum = matrix[i, j];
                        Cotcanxoa = j;
                    }
                }
            }
            Console.WriteLine("Cot co phan tu lon nhat: " + Cotcanxoa);

            for (int i = 0; i < n; i++)
            {
                int newCol = 0;
                for (int j = 0; j < m; j++)
                {
                    if (j == Cotcanxoa) continue;
                    else
                    {
                        newMatrix[i, newCol] = matrix[i, j];
                        newCol++;
                    }
                }
            }
            XuatMaTran(newMatrix, n, m - 1);
        }
        static void Main(string[] args)
        {
            Random rnd = new Random();
            Console.Write("Nhap so hang: ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap so cot: ");
            int m = Convert.ToInt32(Console.ReadLine());

            int[,] matrix = new int[n, m];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    matrix[i, j] = rnd.Next(1,100);
                }
            }
                     
            int choice;
            do
            {
                Console.WriteLine("\nCHUONG TRINH");
                Console.WriteLine("1.Xuat ma tran");
                Console.WriteLine("2.Tim phan tu lon/nho nhat");
                Console.WriteLine("3.Dong co tong lon nhat");
                Console.WriteLine("4.Tong cac so khong phai so nguyen to");
                Console.WriteLine("5.Xoa dong");
                Console.WriteLine("6.Xoa dong chua phan tu lon nhat");
                Console.WriteLine("0.Thoat chuong trinh");
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Vui long nhap dung lua chon");
                }
                switch (choice)
                {
                    case 1:
                        XuatMaTran(matrix, n, m);
                        break;
                    case 2:
                        Console.WriteLine("Phan tu lon nhat: " + TimMax(matrix, n, m));
                        Console.WriteLine("Phan tu nho nhat: " + TimMin(matrix, n, m));
                        break;
                    case 3:
                        Console.WriteLine("Dong co tong lon nhat: " + DongMax(matrix, n, m));
                        break;
                    case 4:
                        Console.Write("Tong cac so khong phai so nguyen to: ");
                        Console.WriteLine(TongSoKoNgTo(matrix, n, m));
                        break;
                    case 5:
                        Console.Write("Nhap dong can xoa: ");
                        int k = Convert.ToInt32(Console.ReadLine());
                        XoaDong(matrix, n, m, k);
                        break;
                    case 6:
                        XoaCotMax(matrix, n, m);
                        break;
                    case 0:
                        Console.WriteLine("Da thoat chuong trinh");
                        break;
                    default:
                        Console.WriteLine("Vui long nhap dung lua chon");
                        break;
                }

            } while (choice != 0);
        }
    }
}