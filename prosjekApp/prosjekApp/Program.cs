using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prosjekApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int zbroj = 0;

            Console.Write("Unesite n: "); 
            int n = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= n; i++) {
                Console.Write("Unesite " + i + " broj: ");
                int broj = Convert.ToInt32(Console.ReadLine());
                zbroj = zbroj + broj;
            }
            double prosjek = zbroj / Convert.ToDouble(n);
            Console.WriteLine("Prosjek " + n + " unesenih brojeva je " + prosjek);
            Console.ReadKey();
        }
    }
}
