using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_1
{
    internal class LinUr
    {
        double k;
        double b;

        public LinUr ( double k, double b)
        {
            this.k = k;
            this.b = b;
        }

        public string Root ()
        {
            double x = -b / k;
            return $"Корень {x}";
        }
    }
}
