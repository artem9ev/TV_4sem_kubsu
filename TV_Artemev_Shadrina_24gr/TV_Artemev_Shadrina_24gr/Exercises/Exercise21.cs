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
        private string text1;
        private string text2;
        private string text3;
        private int number;

        private double answer, F1, F2;
        private double m;
        private bool isV27 = false;
        public Exercise21(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double m = 90, a = 0, o=20;
            int b = rand.Next(4,10)*10;
            text1 = $"{number}. Число вагонов в составе, прибывающем на расформирование, является гауссовской случайной величиной с параметрами: m = {m}, σ = {o}. " +
                $"Какова вероятность того, что в составе окажется менее {b} вагонов? ";
            F1 = TMath.Laplace((b - m) / o);
            F2 = -0.499997;
            answer = Math.Round(F1 - F2,4);
        }
        protected override void v28()
        {
            double a, b, o = 3 * Math.Sqrt(2);
            a = rand.Next(1, 3) * 10;
            b = rand.Next(3, 6) * 10;
            m = 25;
            text2 = $"{number}. Случайная величина Х имеет распределение Гаусса с плотностью вероятности:";
            text3 = $"Определить вероятность попадания значения Х в интервал ({a}; {b}), построить график f(x), указать интервал [m – 3σ; m + 3σ].";
            F1 = TMath.Laplace((b - m) / o);
            F2 = TMath.Laplace((a - m) / o);
            answer = Math.Round(F1 - F2,4);
        }

        public override void Generate(int number)
        {
            this.number = number;
            if (rand.Next(0, 2) == 1)
            {
                isV27 = true;
                v27();
            }
            else
            {
                isV27 = false;
                v28();
            }
        }
        public override void WriteQuestion(Body body)
        {
            Paragraph para = new Paragraph();
            Run run1 = new Run();
            Run run2 = new Run();
            Run run3 = new Run();
            if (isV27)
            {
                run1.AppendChild(new Text(text1));
                para.AppendChild(run1);
                body.AppendChild(para);
            }
            else
            {
                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
                XMLMath.Run mrun = new XMLMath.Run(formula);
                XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);

                formula.AppendChild(new XMLMath.Text("f(x) = "));
                formula.AppendChild(new XMLMath.Fraction(
                    new XMLMath.Numerator(new XMLMath.Text("1")),
                    new XMLMath.Denominator(new XMLMath.Text("6"), new XMLMath.Radical() {
                        Base = new XMLMath.Base(new XMLMath.Text("𝝅")), 
                        Degree = new XMLMath.Degree(new XMLMath.Text(" ")) })));
                formula.AppendChild(new XMLMath.Superscript()
                {
                    Base = new XMLMath.Base(new XMLMath.Text("e")),
                    SuperArgument = new XMLMath.SuperArgument(
                        new XMLMath.Text("-"),
                        new XMLMath.Fraction(
                            new XMLMath.Numerator(new XMLMath.Text("1")),
                            new XMLMath.Denominator(new XMLMath.Text("36"))),
                        new XMLMath.Superscript()
                        {
                            Base = new XMLMath.Base(new XMLMath.Text($"(x-{m})")),
                            SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("2"))
                        }
                    )
                });

                run1.AppendChild(new Text(text2));
                run1.AppendChild(new CarriageReturn());
                run2.AppendChild(mpara);
                run3.AppendChild(new Text(text3));

                body.AppendChild(new Paragraph(run1));
                body.AppendChild(new Paragraph(run2));
                body.AppendChild(new Paragraph(run3));
            }
        }
        public override void WriteAnswer(Body body)
        {
            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text($"{number}. Ф(b)-Ф(a)={F1}-({F2})={answer}");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
