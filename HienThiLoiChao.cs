using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class HienThiLoiChao
    {
        public static void Run()
        {
            Console.WriteLine("Enter your name: ");

            string yourName = Console.ReadLine()!;

            Console.WriteLine("Hello: " + yourName);
        }
    }
}
