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
    internal class Exercise19 : Exercise
    {
        private string text;
        private int number;

        private int p, sigma, delta;
        private bool isV27 = false;
        public Exercise19(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            p = rand.Next(0, 3) + 2;
            text = $"{number}. Найти дисперсию и среднее квадратическое отклонение случайной величины, имеющей плотность распределения ";
            
        }
        protected override void v28()
        {
            sigma = 15;
            delta = 12;
            text = $"{number}. Происходит взвешивание некоторого вещества. Систематические ошибки взвешивания отсутствуют, а случайные подчинены " +
                $"нормальному закону с σ = {sigma} г. С какой вероятностью ошибка очередного взвешивания не превзойдет по абсолютной величине {delta} г?";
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
            Run run = new Run();
            if (isV27)
            {
                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
                XMLMath.Run mrun = new XMLMath.Run(formula);
                XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);

                formula.AppendChild(new XMLMath.Text("f(x) = 2"));
                formula.AppendChild(new XMLMath.Superscript()
                {
                    Base = new XMLMath.Base(new XMLMath.Text("e")),
                    SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("-2x"))
                });
                formula.AppendChild(new XMLMath.Text(" (x≥0)"));

                run.AppendChild(new Text(text));
                body.AppendChild(new Paragraph(run, new Run(mpara)));
            }
            else
            {
                run.AppendChild(new Text(text));
                para.AppendChild(run);
                body.AppendChild(para);
            }
        }
        public override void WriteAnswer(Body body)
        {
            Paragraph para = new Paragraph();
            Run run = new Run();
            if (isV27)
            {
                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
                XMLMath.Run mrun = new XMLMath.Run(formula);
                XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);

                formula.AppendChild(new XMLMath.Text("M(X) = "));
                formula.AppendChild(new XMLMath.Fraction(
                            new XMLMath.Numerator(new XMLMath.Text("1")),
                            new XMLMath.Denominator(new XMLMath.Text($"{p}"))));
                formula.AppendChild(new XMLMath.Text(";"));

                formula.AppendChild(new XMLMath.Text("D(X) = "));
                formula.AppendChild(new XMLMath.Fraction(
                            new XMLMath.Numerator(new XMLMath.Text("1")),
                            new XMLMath.Denominator(new XMLMath.Text($"{p * p}"))));
                formula.AppendChild(new XMLMath.Text(";"));

                formula.AppendChild(new XMLMath.Text("σ(X) = "));
                formula.AppendChild(new XMLMath.Fraction(
                            new XMLMath.Numerator(new XMLMath.Text("1")),
                            new XMLMath.Denominator(new XMLMath.Text($"{p}"))));
                formula.AppendChild(new XMLMath.Text(";"));

                run.AppendChild(mpara);
                para.AppendChild(new Run(new Text($"{number}. ")));
                para.AppendChild(run);
                body.AppendChild(para);
            }
            else
            {
                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
                XMLMath.Run mrun = new XMLMath.Run(formula);
                XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);

                double answer = 2 * TMath.Laplace((double)delta / sigma);

                formula.AppendChild(new XMLMath.Text("P(|X-m|<∆) = 2Ф"));
                formula.AppendChild(new XMLMath.Delimiter(
                    new XMLMath.DelimiterProperties(
                        new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                        new XMLMath.BeginChar() { Val = "(" },
                        new XMLMath.EndChar() { Val = ")" }),
                    new XMLMath.Base(new XMLMath.Fraction(
                            new XMLMath.Numerator(new XMLMath.Text("∆")),
                            new XMLMath.Denominator(new XMLMath.Text("σ"))))
                    ));
                formula.AppendChild(new XMLMath.Text($" = {answer}"));

                run.AppendChild(mpara);
                para.AppendChild(new Run(new Text($"{number}. ")));
                para.AppendChild(run);
                body.AppendChild(para);
            }
        }
    }
}
