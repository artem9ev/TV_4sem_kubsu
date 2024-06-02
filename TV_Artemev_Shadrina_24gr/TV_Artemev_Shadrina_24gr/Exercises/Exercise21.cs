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
    internal class Exercise21 : Exercise
    {
        private string text;
        private int number;

        private double answer, F1, F2;
        public Exercise21(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double m = 90, a = 0, o=20;
            int b = rand.Next(4,10)*10;
            text = $"{number}. Число вагонов в составе, прибывающем на расформирование, является гауссовской случайной величиной с параметрами: m = {m}, σ = {o}. " +
                $"Какова вероятность того, что в составе окажется менее {b} вагонов? ";
           F1 = TMath.func_laplace((b - m) / o);
           F2 = -0.499997;
           answer = Math.Round(F1 - F2,4);
        }
        protected override void v28()
        {
            double m, a, b, o = 3 * Math.Sqrt(2);
            a = rand.Next(1, 3) * 10;
            b = rand.Next(3, 6) * 10;
            m = 25;
            text = $"{number}. Случайная величина Х имеет распределение Гаусса с плотностью вероятности:" +
                $"                 m = {m}  (ТУТ ВМЕСТО M ДОЛЖНА БЫТЬ ФОРМУЛА С M)                " +
                $"  Определить вероятность попадания значения Х в интервал ({a}; {b}), построить график f(x), указать интервал [m – 3σ; m + 3σ].";
            F1 = TMath.func_laplace((b - m) / o);
            F2 = TMath.func_laplace((a - m) / o);
            answer = Math.Round(F1 - F2,4);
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
            Text t = new Text($"{number}. Ф1-Ф2={F1}-({F2})={answer}");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
