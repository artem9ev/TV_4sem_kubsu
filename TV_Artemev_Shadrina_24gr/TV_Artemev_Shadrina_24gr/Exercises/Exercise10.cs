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

        private double answer1, answer2, p, q;
        private int k1, k2, n, k;
        public Exercise10(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            k = rand.Next(0, 5) * 10 + 40;
            k1 = rand.Next(0, 4) * 10 + 40;
            k2 = 75;
            n = 75;
            p = rand.Next(0, 5) * 0.05d + 0.3d;
            q = 1 - p;
            text = $"{number}. Вероятность того, что водитель автомобиля не пристегнут ремнем безопасности, составляет {p}. " +
                $"Какова вероятность того, что из {k2} водителей, остановленных автоинспектором, пристегнуты: " +
                $"а) не менее {k1}; б) {k} водителей?";
        }
        protected override void v28()
        {
            int pchisl = rand.Next(0, 3) + 5;
            p = (double)pchisl / 10;
            q = 1 - p;
            n = rand.Next(0, 5) + 36;
            k = rand.Next(0, 5) + 31;
            k2 = rand.Next(0, 3) + 4;
            k1 = 0;
            text = $"{number}. Известно, что только {pchisl} из 10 младенцев вскармливаются грудным молоком. " +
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
            answer1 = TMath.Laplace((k2 - n * p) / Math.Sqrt(n * p * q)) - TMath.Laplace((k1 - n * p) / Math.Sqrt(n * p * q));
            answer2 = TMath.Get_f((k - n * p) / Math.Sqrt(n * p * q)) / Math.Sqrt(n * p * q);

            XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
            XMLMath.Run mrun = new XMLMath.Run(formula);
            XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);

            // блять.
            formula.AppendChild(new XMLMath.Text($"a) "));
            formula.AppendChild(new XMLMath.Subscript() { Base = new XMLMath.Base(new XMLMath.Text("P")), SubArgument = new XMLMath.SubArgument(new XMLMath.Text($"{n}")) });
            formula.AppendChild(new XMLMath.Text($"({k1}≤{k}≤{k2}) = ")); // ?????????????????????????????????????????????????????????????
            formula.AppendChild(new XMLMath.Subscript() { Base = new XMLMath.Base(new XMLMath.Text("Ф")), SubArgument = new XMLMath.SubArgument(new XMLMath.Text($"0")) });
            formula.AppendChild(new XMLMath.Text($"("));
            formula.AppendChild(new XMLMath.Subscript() { Base = new XMLMath.Base(new XMLMath.Text("x")), SubArgument = new XMLMath.SubArgument(new XMLMath.Text($"2")) });
            formula.AppendChild(new XMLMath.Text($")-"));
            formula.AppendChild(new XMLMath.Subscript() { Base = new XMLMath.Base(new XMLMath.Text("Ф")), SubArgument = new XMLMath.SubArgument(new XMLMath.Text($"0")) });
            formula.AppendChild(new XMLMath.Text($"("));
            formula.AppendChild(new XMLMath.Subscript() { Base = new XMLMath.Base(new XMLMath.Text("x")), SubArgument = new XMLMath.SubArgument(new XMLMath.Text($"1")) });
            formula.AppendChild(new XMLMath.Text($") = {answer1}"));

            formula.AppendChild(new CarriageReturn());
            formula.AppendChild(new XMLMath.Text($"б) "));
            formula.AppendChild(new XMLMath.Subscript() { Base = new XMLMath.Base(new XMLMath.Text("P")), SubArgument = new XMLMath.SubArgument(new XMLMath.Text($"{n}")) });
            formula.AppendChild(new XMLMath.Text($"({k}) = {answer2}"));

            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text($"{number}. ");
            run.AppendChild(t);
            run.AppendChild(mpara);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
