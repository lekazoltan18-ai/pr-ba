using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Mennyiség:");
            int mennyiseg = int.Parse(Console.ReadLine());
            Console.WriteLine($"Meterben:{(double)mennyiseg / 1000} m");
            Console.WriteLine($"Decimeterben:{(double)mennyiseg / 100} dm");
            Console.WriteLine($"Centimeterben:{(double)mennyiseg / 10} cm");
            Console.ReadKey();
        }
    }
}
