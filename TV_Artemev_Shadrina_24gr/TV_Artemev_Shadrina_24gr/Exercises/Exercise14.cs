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
    internal class Exercise14 : Exercise
    {
        private string text;
        private int number;

        private double MX;
        public Exercise14(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            int n = 250;
            double p = rand.Next(0, 3) * 0.001d + 0.007d;
            text = $"{number}. Воздушный шар при надувании лопается с вероятностью {p}. Составить ряд распределения числа " +
                $"лопнувших шаров при надувании {n} штук. Найти M(X) этой случайной величины.";
            MX = n * p;
        }
        protected override void v28()
        {
            int n = 150;
            double p = rand.Next(0, 4) * 0.1d + 0.2d;
            text = $"{number}. Вероятность того, что покупателю потребуется обувь 38го размера, равна {p}. Составить ряд " +
                $"распределения числа покупателей, которые потребуют обувь 38го размера, среди {n} посетителей обувного магазина. " +
                $"Найти M(X) этой случайной величины.";
            MX = n * p;
        }

        public override void Generate(int number)
        {
            MX = 0d;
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
            Text t = new Text($"{number}. MX: {MX};");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
