using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class UngDungChuyenDoiTienTe
    {
        public static void Run()
        {
            double rate = 23000; // 1 USD = 23,000 VND

            
            Console.Write("Nhap so tien USD: ");
            double usd = Convert.ToDouble(Console.ReadLine());

           
            double vnd = usd * rate;

            
            Console.WriteLine($"{usd} USD = {vnd} VND");
        }
    }
}
