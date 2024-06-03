using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accord.Math;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;

namespace TV_Artemev_Shadrina_24gr
{
    internal class Exercise17 : Exercise
    {
        private string text;
        private int number;

        private bool isV27 = false;
        private XMLMath.Run runF;
        private XMLMath.Run runX1;
        private XMLMath.Run runX2;
        private double p, y;
        public Exercise17(Random rand) : base(rand)
        {
            
        }
        protected override void v27()
        {
            p = rand.Next(0, 4) + 2;
            runF = new XMLMath.Run();
            runX1 = new XMLMath.Run(new XMLMath.Text("0, x < 0"));
            runX2 = new XMLMath.Run(new XMLMath.Text("0, x > 2"));

            runF.AppendChild(new XMLMath.RunProperties());
            XMLMath.Delimiter delimiter = new XMLMath.Delimiter(
                new XMLMath.Base(
                    new XMLMath.Text($"{p}x - "),
                    new XMLMath.Superscript()
                    {
                        Base = new XMLMath.Base(new XMLMath.Text("x")),
                        SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("2"))
                    })
                );
            runF.AppendChild(new XMLMath.Text("a"));
            runF.AppendChild(delimiter);
            runF.AppendChild(new XMLMath.Text(", 0 ≤ x ≤ 2"));
        }
        protected override void v28()
        {
            p = rand.Next(0, 4) + 1;
            runF = new XMLMath.Run();
            runX1 = new XMLMath.Run(
                new XMLMath.Text("0, x ≤ -"), 
                new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("𝝅")), new XMLMath.Denominator(new XMLMath.Text("2")))
                );
            runX2 = new XMLMath.Run(
                new XMLMath.Text("0, x > "),
                new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("𝝅")), new XMLMath.Denominator(new XMLMath.Text("2")))
                );

            runF.AppendChild(new XMLMath.Text("a ⋅ "));
            runF.AppendChild(new XMLMath.Superscript()
            {
                Base = new XMLMath.Base(new XMLMath.Text("cos")),
                SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("2"))
            });
            runF.AppendChild(new XMLMath.Text($"({p}x) , -"));
            runF.AppendChild(new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("𝝅")), new XMLMath.Denominator(new XMLMath.Text("2"))));
            runF.AppendChild(new XMLMath.Text(" < x ≤ "));
            runF.AppendChild(new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("𝝅")), new XMLMath.Denominator(new XMLMath.Text("2"))));
        }

        public override void Generate(int number)
        {
            this.number = number;
            text = $"{number}. Дана плотность вероятности f(x) непрерывной случайной величины X.";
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

            formula.AppendChild(new XMLMath.Text("f(x) = "));
            formula.AppendChild(delimiter);

            Paragraph para = new Paragraph();
            Run run = new Run(
                new Text(text),
                new CarriageReturn(),
                new Text("Требуется:"),
                new CarriageReturn(),
                new Text("1) найти параметр a;"),
                new CarriageReturn(),
                new Text("2) найти функцию распределения F(x);"),
                new CarriageReturn(),
                new Text("3) построить графики f(x) и F(x);"),
                new CarriageReturn(),
                new Text("4) найти ассиметрию и эксцесс X;"));
            para.AppendChild(run);
            body.AppendChild(para);
            body.AppendChild(new Paragraph(runFormula));
        }
        public override void WriteAnswer(Body body)
        {
            XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
            XMLMath.Run mrun = new XMLMath.Run(formula);
            XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);

            if (isV27)
            {
                double x1 = 2;
                double x0 = 0;
                double a = 6 / (12 * p - 16);
                XMLMath.Matrix matr = new XMLMath.Matrix(
                new XMLMath.MatrixProperties(
                    new XMLMath.MatrixColumns(
                        new XMLMath.MatrixColumn(
                            new XMLMath.MatrixColumnProperties(
                                new XMLMath.MatrixColumnCount() { Val = 1 },
                                new XMLMath.MatrixColumnJustification() { Val = XMLMath.HorizontalAlignmentValues.Left })))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text($"0, x<{x0}"))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new XMLMath.Text($"{2 * a}"),
                            new XMLMath.Superscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text($"x")),
                                SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("2"))
                            },
                            new XMLMath.Text($"-{a}"),
                            new XMLMath.Superscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text($"x")),
                                SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("3"))
                            },
                            new XMLMath.Text($"/3"),
                            new XMLMath.Text($", {x0}≤x≤{x1}"))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text($"1, x>{x1}")))
                    );
                formula.AppendChild(new XMLMath.Text("F(x) = "));
                formula.AppendChild(new XMLMath.Delimiter(
                    new XMLMath.DelimiterProperties(
                        new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                        new XMLMath.BeginChar() { Val = "{" },
                        new XMLMath.EndChar() { Val = "" }),
                    new XMLMath.Base(matr)));
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"a = {a}"));
            }
            else
            {
                double a = 2 / Math.PI;
                XMLMath.Matrix matr = new XMLMath.Matrix(
                new XMLMath.MatrixProperties(
                    new XMLMath.MatrixColumns(
                        new XMLMath.MatrixColumn(
                            new XMLMath.MatrixColumnProperties(
                                new XMLMath.MatrixColumnCount() { Val = 1 },
                                new XMLMath.MatrixColumnJustification() { Val = XMLMath.HorizontalAlignmentValues.Left })))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text($"0, x<-"),
                            new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("𝝅")), new XMLMath.Denominator(new XMLMath.Text("2"))))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new Text("sin"), new XMLMath.Text($"({2 * p}x)")), 
                                new XMLMath.Denominator(new XMLMath.Text($"{2 * p}𝝅"))
                                ),
                            new XMLMath.Text($"+"),
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new XMLMath.Text($"x")),
                                new XMLMath.Denominator(new XMLMath.Text($"𝝅"))
                                ),
                            new XMLMath.Text($"+"),
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new XMLMath.Text($"1")),
                                new XMLMath.Denominator(new XMLMath.Text($"2"))
                                ),
                            new XMLMath.Text($", -"),
                            new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("𝝅")), new XMLMath.Denominator(new XMLMath.Text("2"))),
                            new XMLMath.Text("≤x≤"),
                            new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("𝝅")), new XMLMath.Denominator(new XMLMath.Text("2")))
                            )),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text($"1, x>"),
                            new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("𝝅")), new XMLMath.Denominator(new XMLMath.Text("2")))))
                    );
                formula.AppendChild(new XMLMath.Text("F(x) = "));
                formula.AppendChild(new XMLMath.Delimiter(
                    new XMLMath.DelimiterProperties(
                        new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                        new XMLMath.BeginChar() { Val = "{" },
                        new XMLMath.EndChar() { Val = "" }),
                    new XMLMath.Base(matr)));
                formula.AppendChild(new CarriageReturn());

                formula.AppendChild(new XMLMath.Text($"a = {a}"));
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
