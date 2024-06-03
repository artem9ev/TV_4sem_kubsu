using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;

namespace TV_Artemev_Shadrina_24gr
{
    internal class Exercise16 : Exercise
    {
        private string text;
        private int number;

        private bool isV27 = false;
        private XMLMath.Run runF;
        private XMLMath.Run runX1;
        private XMLMath.Run runX2;
        private XMLMath.OfficeMath formulaAB;
        private double alpha, beta, p, y;
        public Exercise16(Random rand) : base(rand)
        {
            
        }
        protected override void v27()
        {
            p = rand.Next(0, 3) + 2;
            y = rand.Next(0, 3) + 1;
            runF = new XMLMath.Run();
            runX1 = new XMLMath.Run(new XMLMath.Text("0, x ≤ 0"));
            runX2 = new XMLMath.Run(new XMLMath.Text("0, x > 3"));
            XMLMath.Fraction fraction = new XMLMath.Fraction(
                new XMLMath.Numerator(new XMLMath.Text("1")),
                new XMLMath.Denominator(new XMLMath.Text($"{p}")));
            runF.AppendChild(fraction);
            runF.AppendChild(new XMLMath.RunProperties(new XMLMath.NormalText()));
            runF.AppendChild(new XMLMath.Subscript() { 
                Base = new XMLMath.Base(new XMLMath.Text("log")), 
                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("2"))});
            runF.AppendChild(new XMLMath.RunProperties());
            XMLMath.Delimiter delimiter = new XMLMath.Delimiter(
                new XMLMath.Base(new XMLMath.Text($"x + {y}")));
            runF.AppendChild(delimiter);
            runF.AppendChild(new XMLMath.Text(", 0 < x ≤ 3"));

            formulaAB = new XMLMath.OfficeMath();
            formulaAB.AppendChild(new XMLMath.Text("α = 0; β = 1."));
            alpha = 0;
            beta = 1;
        }
        protected override void v28()
        {
            p = rand.Next(0, 2) + 2;
            y = rand.Next(0, 3) + 1;
            runF = new XMLMath.Run();
            runX1 = new XMLMath.Run(new XMLMath.Text("0, x ≤ 0"));
            runX2 = new XMLMath.Run(new XMLMath.Text("0, x > 1"));

            runF.AppendChild(new XMLMath.Superscript()
            {
                Base = new XMLMath.Base(new XMLMath.Text($"{p}")),
                SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("x"))
            });
            runF.AppendChild(new XMLMath.Text($" - {y}, 0 < x ≤ 1"));

            formulaAB = new XMLMath.OfficeMath();

            formulaAB.AppendChild(new XMLMath.Text("α = -"));
            formulaAB.AppendChild(new XMLMath.Fraction(
                new XMLMath.Numerator(new XMLMath.Text("2")),
                new XMLMath.Denominator(new XMLMath.Text("3"))));
            formulaAB.AppendChild(new XMLMath.Text("; β = "));
            formulaAB.AppendChild(new XMLMath.Fraction(
                new XMLMath.Numerator(new XMLMath.Text("2")),
                new XMLMath.Denominator(new XMLMath.Text("3"))));
            alpha = -2d / 3d;
            beta = 2d / 3d;
        }

        public override void Generate(int number)
        {
            this.number = number;
            text = $"{number}. Дана функция распределения F(x) непрерывной случайной величины X.";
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
            XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
            XMLMath.Run mrun = new XMLMath.Run(formula);
            XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);
            Run runFormula = new Run(mpara);

            // матричка
            XMLMath.Matrix matr = new XMLMath.Matrix(
                new XMLMath.MatrixProperties(
                    new XMLMath.MatrixColumns(
                        new XMLMath.MatrixColumn(
                            new XMLMath.MatrixColumnProperties(
                                new XMLMath.MatrixColumnCount() { Val = 1 },
                                new XMLMath.MatrixColumnJustification() { Val = XMLMath.HorizontalAlignmentValues.Left })))),
                new XMLMath.MatrixRow(
                    new XMLMath.Base(runX1)),
                new XMLMath.MatrixRow(
                    new XMLMath.Base(runF)),
                new XMLMath.MatrixRow(
                    new XMLMath.Base(runX2))
                );

            // растягиваемые скобочки
            XMLMath.Delimiter delimiter = new XMLMath.Delimiter(
                new XMLMath.DelimiterProperties(
                    new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                    new XMLMath.BeginChar() { Val = "{" },
                    new XMLMath.EndChar() { Val = "" }),
                new XMLMath.Base(matr));

            formula.AppendChild(new XMLMath.Text("F(x) = "));
            formula.AppendChild(delimiter);

            XMLMath.Run mrunAB = new XMLMath.Run(formulaAB);
            XMLMath.Paragraph mparaAB = new XMLMath.Paragraph(mrunAB);
            Run runFormulaAB = new Run(mparaAB);

            Paragraph para = new Paragraph();
            Run run = new Run(
                new Text(text),
                new CarriageReturn(),
                new Text("Требуется:"),
                new CarriageReturn(),
                new Text("1) найти плотность вероятности f(x);"),
                new CarriageReturn(),
                new Text("2) построить графики F(x) и f(x);"),
                new CarriageReturn(),
                new Text("3) найти M(X), D(X), σ(X);"),
                new CarriageReturn(),
                new Text("4) найти P(α < X < β) для данных α, β;"));
            para.AppendChild(run);
            body.AppendChild(para);
            body.AppendChild(new Paragraph(runFormula));
            body.AppendChild(new Paragraph(runFormulaAB));
        }
        public override void WriteAnswer(Body body)
        {
            XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
            XMLMath.Run mrun = new XMLMath.Run(formula);
            XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);

            if (isV27)
            {
                double x1 = 3;
                double x0 = 0;
                //double ansF = 1 / p / Math.Log(2) / (x1 + y);
                double MX = (x1 + y - y) * Math.Log(x1 + y) / p / Math.Log(2) - (x0 + y - y) * Math.Log(x0 + y) / p / Math.Log(2);
                double DX = (y * Math.Log(x1 + y) + x1 * x1 / 2 - y * x1) / p / Math.Log(2) - (y * Math.Log(x0 + y) + x0 * x0 / 2 - y * x0) / p / Math.Log(2);
                double SX = Math.Sqrt(DX);
                double PX = Math.Log(beta + y) / p - Math.Log(alpha + y) / p;
                XMLMath.Matrix matr = new XMLMath.Matrix(
                new XMLMath.MatrixProperties(
                    new XMLMath.MatrixColumns(
                        new XMLMath.MatrixColumn(
                            new XMLMath.MatrixColumnProperties(
                                new XMLMath.MatrixColumnCount() { Val = 1 },
                                new XMLMath.MatrixColumnJustification() { Val = XMLMath.HorizontalAlignmentValues.Left })))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text("0, x≤0"))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new XMLMath.Text("1")),
                                new XMLMath.Denominator(new Text($"{p}ln"), new XMLMath.Text($"(2)(x+{y})"))
                                )),
                            new XMLMath.Text($", 0<x≤3")),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text("0, x>3")))
                    );
                formula.AppendChild(new XMLMath.Text("f(x) = "));
                formula.AppendChild(new XMLMath.Delimiter(
                    new XMLMath.DelimiterProperties(
                        new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                        new XMLMath.BeginChar() { Val = "{" },
                        new XMLMath.EndChar() { Val = "" }),
                    new XMLMath.Base(matr)));
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"M(x) = {MX}"));
                /*formula.AppendChild(new XMLMath.Fraction(
                    new XMLMath.Numerator(new XMLMath.Text("3-y"), new Text("ln"), new XMLMath.Text("(3+y)-y"), new Text("ln"), new XMLMath.Text("(y)")),
                    new XMLMath.Denominator(new XMLMath.Text($"{p}"), new Text("ln"), new XMLMath.Text("(2)")))
                    );*/
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"D(x) = {DX}"));
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"σ(x) = {SX}"));
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"P(α < X < β) = {PX}"));
                formula.AppendChild(new CarriageReturn());
            }
            else
            {
                double x1 = 1;
                double x0 = 0;
                double MX = (x1 * p - p / Math.Log(p)) - (x0 - 1 / Math.Log(p));
                double DX = (x1 * x1 * p + 2 * p / Math.Log(p) / Math.Log(p) - 2 * x1 * p / Math.Log(p)) -
                    (x0 * x0 + 2 / Math.Log(p) / Math.Log(p) - 2 * x1 / Math.Log(p));
                double SX = Math.Sqrt(DX);
                double PX = Math.Pow(p, beta) - 1 - (Math.Pow(p, alpha) - 1);
                XMLMath.Matrix matr = new XMLMath.Matrix(
                new XMLMath.MatrixProperties(
                    new XMLMath.MatrixColumns(
                        new XMLMath.MatrixColumn(
                            new XMLMath.MatrixColumnProperties(
                                new XMLMath.MatrixColumnCount() { Val = 1 },
                                new XMLMath.MatrixColumnJustification() { Val = XMLMath.HorizontalAlignmentValues.Left })))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text("0, x≤0"))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new Text($"ln"), 
                            new XMLMath.Text($"({p})"),
                            new XMLMath.Superscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text($"{p}")),
                                SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("x"))
                            },
                            new XMLMath.Text($", 0<x≤1"))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text("0, x>1")))
                    );
                formula.AppendChild(new XMLMath.Text("f(x) = "));
                formula.AppendChild(new XMLMath.Delimiter(
                    new XMLMath.DelimiterProperties(
                        new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                        new XMLMath.BeginChar() { Val = "{" },
                        new XMLMath.EndChar() { Val = "" }),
                    new XMLMath.Base(matr)));
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"M(x) = {MX}"));
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"D(x) = {DX}"));
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"σ(x) = {SX}"));
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"P(α < X < β) = {PX}"));
                formula.AppendChild(new CarriageReturn());
            }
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
