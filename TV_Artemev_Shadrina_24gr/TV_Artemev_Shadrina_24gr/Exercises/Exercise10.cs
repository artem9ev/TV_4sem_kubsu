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
    internal class Exercise10 : Exercise
    {
        private string text;
        private int number;

        private double answer1, answer2, p, q, F1, F2;
        private int k1, k2, n, k;
        public Exercise10(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double x1, x2;
            do
            {
                n = 75;
                p = rand.Next(0, 5) * 0.05 + 0.3;
                q = 1 - p;
                k1 = rand.Next(0, 4) * 10 + 40;
                k2 = n;
                x1 = (k1 - n * p) / Math.Sqrt(n * p * q);
                x2 = (k2 - n * p) / Math.Sqrt(n * p * q);
                F1 = TMath.Laplace(x1);
                F2 = TMath.Laplace(x2);
            } while (Math.Abs(x1) > 4 || Math.Abs(F1) == Math.Abs(F2));
            answer1 = Math.Round(F2 - F1, 4);

            double x;
            do
            {
                k = rand.Next(0, 5) * 5 + 20;
                x = (k - n * p) / Math.Sqrt(n * p * q);
                answer2 = Math.Round(TMath.Get_f(x) / Math.Sqrt(n * p * q), 4);
            } while (answer2 <= 0.0001);

            text = $"{number}. Вероятность того, что водитель автомобиля не пристегнут ремнем безопасности, составляет {p}. " +
                    $"Какова вероятность того, что из {n} водителей, остановленных автоинспектором, пристегнуты: " +
                    $"а) не менее {k1}; б) {k} водителей?";
        }
        protected override void v28()
        {

            double x;
            do
            {
                p = (double)(rand.Next(5, 8)) / 10;
                q = 1 - p;
                n = rand.Next(30, 50);
                k = rand.Next(n / 2, n);

                x = (k - n * p) / Math.Sqrt(n * p * q);
            } while (x > 4);
            answer2 = Math.Round(TMath.Get_f(x) / Math.Sqrt(n * p * q), 4);

            double x1, x2;
            do
            {
                k1 = 0;
                k2 = rand.Next(k / 2 - 10, n - 6);
                x1 = (k1 - n * p) / Math.Sqrt(n * p * q);
                x2 = (k2 - n * p) / Math.Sqrt(n * p * q);
                F1 = TMath.Laplace(x1);
                F2 = TMath.Laplace(x2);
            } while (Math.Abs(x2) > 4 || Math.Abs(F1) == Math.Abs(F2));

            answer1 = Math.Round(F2 - F1, 4);
            text = $"{number}. Известно, что только {p * 10} из 10 младенцев вскармливаются грудным молоком. " +
              $"На участке педиатра Ивановой наблюдается {n} детей в возрасте до одного года. Какова вероятность того, что на ее участке: " +
              $"а) не более {k2} малышей находятся на искусственном вскармливании; б) {k} детей находятся на грудном вскармливании?";
        }

        public override void Generate(int number)
        {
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
            XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
            XMLMath.Run mrun = new XMLMath.Run(formula);
            XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);

            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text($"{number}. Ф(x2)-Ф(x1)={F2}-({F1})={answer1}; Ф(x)={answer2}");
            run.AppendChild(t);
            run.AppendChild(mpara);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}