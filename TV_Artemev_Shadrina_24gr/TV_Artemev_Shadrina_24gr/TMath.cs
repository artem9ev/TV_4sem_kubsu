using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TV_Artemev_Shadrina_24gr
{
    internal static class TMath
    {
        public static float Comb(int n, int k)
        {
            int c = 1;
            int z = 1;
            for (int k1 = 1, n1 = n; k1 <= k; k1++, n1--)
            {
                c *= n1;
                z *= k1;
            }
            return (float)c / z;
        }
        public static float Fact(int n)
        {
            int p = 1;
            for (int i = 2; i <= n; i++)
            {
                p *= i;
            }
            return p;
        }
        public static double Laplace(double x) //возвращает значение Ф(х)
        {
            double h = x / 100000.0;
            double integral = 0;
            int n = 100000;

            List<double> x_vals = new List<double>(n + 1);
            for (int i = 0; i < n; i++)
            {
                x_vals.Add(i * h);
            }

            for (int i = 1; i < x_vals.Count; i++)
            {
                integral += (h / 6) * (Get_f(x_vals[i - 1]) + 4 * Get_f((x_vals[i] + x_vals[i - 1]) / 2) + Get_f(x_vals[i]));
            }
            return Math.Round(integral,4);
        }
        public static double Get_f(double x) //то что под интегралом
        {
            return (1.0 / Math.Sqrt(2 * Math.PI)) * Math.Exp(-(x * x) / 2);
        }
    }
}
