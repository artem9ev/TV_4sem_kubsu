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
    internal class Exercise12 : Exercise
    {
        private string text;
        private int number;

        private int n1;
        private double MX, DX, SX;
        private double[] x, y;
        public Exercise12(Random rand) : base(rand)
        {
            MX = 0d;
            DX = 0d;
            SX = 0d;
        }
        protected override void v27()
        {
            double n = 5;
            double var = rand.Next(3, 8);
            double p = 1 / n;
            double q = 1 - p;
            text = $"{number}. Контрольное задание состоит из 5 вопросов. На каждый из них дается {var} варианта ответов, " +
                $"только один из которых правильный. Составьте ряд распределения числа правильных ответов для испытуемого, " +
                $"не знающего ответы (предполагается, что ответ выбирается наудачу). " +
                $"Найти М(Х), D(X), σ(X), F(X) этой случайной величины. Построить график F(X). ";
            n1 = (int)n + 1;
            x = new double[n1];
            y = new double[n1];
            for (int i = 0; i < n1; i++)
            {
                x[i] = i;
                y[i] = TMath.Comb(6, i) * Math.Pow(q, (n1 - i)) * Math.Pow(p, i);
                MX += x[i] * y[i];
                DX += (x[i] - MX) * (x[i] - MX) * y[i];
                SX = Math.Sqrt(DX);
            }
        }
        protected override void v28()
        {
            int n = 8;
            int m = rand.Next(2, 5);
            double p = 1d / m;
            double q = 1d - p;
            string amount = "";
            switch (m)
            {
                case 2:
                    amount = "половина";
                    break;
                case 3:
                    amount = "треть";
                    break;
                case 4:
                    amount = "четверть";
                    break;
            }
            text = $"{number}. Подсчитано, что {amount} женщин, посещающих продовольственный магазин, покупает обезжиренный йогурт. " +
                $"Составить ряд распределения числа женщин, купивших обезжиренный йогурт, если магазин посетили {n} женщин. " +
                $"Найти М(Х), D(X), σ(X), F(X) этой случайной величины. Построить график F(X).";
            n1 = n + 1;
            x = new double[n1];
            y = new double[n1];
            for (int i = 0; i < n1; i++)
            {
                x[i] = i;
                y[i] = TMath.Comb(6, i) * Math.Pow(q, (n1 - i)) * Math.Pow(p, i);
                MX += x[i] * y[i];
                DX += (x[i] - MX) * (x[i] - MX) * y[i];
                SX = Math.Sqrt(DX);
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
            XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
            XMLMath.Run mrun = new XMLMath.Run(formula);
            XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);
            Run formulaRun = new Run(mpara);

            // матричка
            XMLMath.Matrix matr = new XMLMath.Matrix(
                new XMLMath.MatrixProperties(
                    new XMLMath.MatrixColumns(
                        new XMLMath.MatrixColumn(
                            new XMLMath.MatrixColumnProperties(
                                new XMLMath.MatrixColumnCount() { Val = 1 },
                                new XMLMath.MatrixColumnJustification() { Val = XMLMath.HorizontalAlignmentValues.Left }))))
                );

            double y0 = 0d;
            matr.AppendChild(new XMLMath.MatrixRow(new XMLMath.Base(
                new XMLMath.Run(new XMLMath.Text($"{y0}; x <= {x[0]}")))));
            double x0, x1;
            for (int i = 0; i < n1 - 1; i++)
            {
                x0 = x[i];
                x1 = x[i + 1];
                y0 += y[i];
                matr.AppendChild(new XMLMath.MatrixRow(new XMLMath.Base(
                    new XMLMath.Run(new XMLMath.Text($"{y0}; {x0} < x <= {x1}")))));
            }
            matr.AppendChild(new XMLMath.MatrixRow(new XMLMath.Base(
                new XMLMath.Run(new XMLMath.Text($"{y[n1 - 1]}; {x[n1 - 1]} < x")))));

            // растягиваемые скобочки
            XMLMath.Delimiter delimiter = new XMLMath.Delimiter(
                new XMLMath.DelimiterProperties(
                    new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                    new XMLMath.BeginChar() { Val = "{" },
                    new XMLMath.EndChar() { Val = "" }),
                new XMLMath.Base(matr));

            formula.AppendChild(new XMLMath.Text("F(X) = "));
            formula.AppendChild(delimiter);

            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text($"{number}. M(X): {MX}; D(X): {DX}; σ(X): {SX}");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
            body.AppendChild(new Paragraph(formulaRun));
        }
    }
}
