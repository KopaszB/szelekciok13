using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int eredmeny = 0;
            Console.Write("Első szám: ");
            int.TryParse(Console.ReadLine(), out int szam1);

            Console.Write("Második szám: ");
            int.TryParse(Console.ReadLine(), out int szam2);

            if (szam1>szam2)
            {
                eredmeny = szam1 - szam2;
                Console.WriteLine($"Különbség: {eredmeny}");
            }
            else if (szam2>szam1)
            {
                eredmeny = szam2 - szam1;
                Console.WriteLine($"Különbség: {eredmeny}");
            }
            else
            {
                Console.WriteLine("A két szám egyenlő!");
            }
            Console.ReadKey();
        }
    }
}
