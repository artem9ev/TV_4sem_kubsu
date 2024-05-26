using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TV_Artemev_Shadrina_24gr
{
    internal static class TMath
    {
        public static int Comb(int n, int k)
        {
            int c = 1;
            int z = 1;
            for (int k1 = 1, n1 = n; k1 <= k; k1++, n1--)
            {
                c *= k1;
                z *= n1;
            }
            return c / z;
        }
        public static int Fact(int n)
        {
            int p = 1;
            for (int i = 2; i <= n; i++)
            {
                p *= i;
            }
            return p;
        }

    }
}
