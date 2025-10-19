using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double k = Convert.ToDouble(Console.ReadLine());
            double b = Convert.ToDouble(Console.ReadLine());
            LinUr linUr = new LinUr( k, b );
            Console.WriteLine( linUr.Root());
            Console.ReadKey();
        }
    }
}
