using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;

namespace TV_Artemev_Shadrina_24gr
{
    internal class Exercise13 : Exercise
    {
        private string text;
        private int number;

        private int n1;
        private double MX, DX, SX;
        private double[] x, y;
        public Exercise13(Random rand) : base(rand)
        {
            MX = 0d;
            DX = 0d;
            SX = 0d;
            x = null;
            y = null;
        }
        protected override void v27()
        {
            int nMan = rand.Next(4, 8);
            int nWoman = rand.Next(4, 8);
            int n = 4;
            text = $"{number}. Из группы в {nMan} мужчин и {nWoman} женщин случайным образом выбирают {n} человека. Составить ряд " +
                $"распределения числа мужчин среди выбранных людей. Найти M(X) и D(X) этой случайной величины.";
            n1 = n + 1;
            x = new double[n1];
            y = new double[n1];
            for (int i = 0; i < n1; i++)
            {
                x[i] = i;
                y[i] = TMath.Comb(nMan, (int)x[i]) * TMath.Comb(nWoman, (n - (int)x[i])) / TMath.Comb((nMan + nWoman), n);
                MX += x[i] * y[i];
                DX += (x[i] - MX) * (x[i] - MX) * y[i];
            }
        }
        protected override void v28()
        {
            double p = rand.Next(0, 5) * 0.05d + 0.1d;
            double q = 1 - p;
            int n = 4;
            text = $"{number}. Школьник решает {n} примера по математике. Вероятность сделать ошибку в вычислениях одного примера равна {p}. " +
                $"Составить ряд распределения числа правильно решенных примеров.";
            n1 = n + 1;
            x = new double[n1]; 
            y = new double[n1];
            for (int i = 0; i < n1; i++)
            {
                x[i] = i;
                y[i] = TMath.Comb(n, i) * Math.Pow(p, i) * Math.Pow(q, n - i);
                MX += x[i] * y[i];
                DX += (x[i] - MX) * (x[i] - MX) * y[i];
            }
        }

        public override void Generate(int number)
        {
            MX = 0d;
            DX = 0d;
            SX = 0d;
            x = null;
            y = null;
            this.number = number;
            if (rand.Next(0, 2) == 1)
            {
                v27();
            }
            else
            {
                v28();
            }
        }
        public override void WriteQuestion(Body body)
        {
            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text(text);
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
        public override void WriteAnswer(Body body)
        {
            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text($"{number}. MX: {MX}; DX: {DX};");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
