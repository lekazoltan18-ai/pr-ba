using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            int be = 0;
            int.TryParse(Console.ReadLine(), out be);

            double kerulet = 2 * be * Math.PI;
            double terulet = Math.Pow(be, 2) * Math.PI;
            Console.WriteLine(Math.PI);
            Console.WriteLine(Math.Round(terulet,4));
            Console.ReadKey();
        }
    }
}
