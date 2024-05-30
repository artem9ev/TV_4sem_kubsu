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
    internal class Exercise11 : Exercise
    {
        private string text;
        private int number;

        private double answer;
        public Exercise11(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double n = 1000;
            n += rand.Next(0,2)*9000;
            double p = rand.Next(3, 7) / n;
            text = $"{number}. Магазин получил партию из {n} хрустальных графинов. " +
                $"Вероятность того, что при транспортировке графин разбивается, равна {p}. " +
                $"Найдите вероятность того, что магазин получит хотя бы один разбитый графин.";
            answer = 1 - Math.Pow(Math.E, (-1) * n * p);
        }

        protected override void v28()
        {
            double n = 1000;
            n += rand.Next(0, 2) * 9000;
            double p = rand.Next(1, 4) / n;
            double m = rand.Next(3, 4);
            text = $"{number}. Учебник издан тиражом {n} экземпляров. " +
                $"Вероятность того, что экземпляр учебника неправильно сброшюрован, равна {p}. " +
                $"Найдите вероятность того, что тираж содержит ровно {m} бракованных книг.";
            answer = (Math.Pow(n*p,m)* Math.Pow(Math.E, (-1) * n * p)) /(TMath.Fact((int)m));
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
            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text($"{number}. {answer};");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
