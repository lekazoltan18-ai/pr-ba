using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4._1.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Hosszusag");
            int miliMeter = int.Parse(Console.ReadLine());
            Console.WriteLine($"\nMéter:{miliMeter/1000}");
            Console.WriteLine($"Deciméter:{miliMeter-(miliMeter/1000)*1000/100}");
            Console.ReadLine();
        }
    }
}
