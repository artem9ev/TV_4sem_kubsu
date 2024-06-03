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
    internal class Exercise18 : Exercise
    {
        private string text;
        private int number;

        private bool isV27 = false;
        private XMLMath.Run runF;
        private XMLMath.Run runX1;
        private XMLMath.Run runX2;
        private XMLMath.Run runX3;
        private XMLMath.OfficeMath formulaAB;
        private double alpha, beta;
        public Exercise18(Random rand) : base(rand)
        {
            
        }
        protected override void v27()
        {
            alpha = rand.Next(0, 4) - 1;
            beta = rand.Next(0, 4) + 6;
            runF = new XMLMath.Run();
            runX1 = new XMLMath.Run(new XMLMath.Text("0, x≤-2;"));
            runX2 = new XMLMath.Run(
                new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("2")), new XMLMath.Denominator(new XMLMath.Text("9"))),
                new XMLMath.Text(", 4<x≤ "),
                new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("11")), new XMLMath.Denominator(new XMLMath.Text("2"))),
                new XMLMath.Text(";")
                );
            runX3 = new XMLMath.Run(
                new XMLMath.Text("0, x>"),
                new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("11")), new XMLMath.Denominator(new XMLMath.Text("2"))),
                new XMLMath.Text(";")
                );

            runF.AppendChild(new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("1")), new XMLMath.Denominator(new XMLMath.Text("27"))));
            XMLMath.Delimiter delimiter = new XMLMath.Delimiter(
                new XMLMath.Base(new XMLMath.Text("x + 2")));
            runF.AppendChild(delimiter);
            runF.AppendChild(new XMLMath.Text(", -2<x≤4;"));

            formulaAB = new XMLMath.OfficeMath();
            formulaAB.AppendChild(new XMLMath.Text($"α = {alpha}; β = {beta}."));
        }
        protected override void v28()
        {
            alpha = rand.Next(0, 4) - 2;
            beta = rand.Next(0, 4) + 3;
            runF = new XMLMath.Run();
            runX1 = new XMLMath.Run(new XMLMath.Text("0, x≤1;"));
            runX2 = new XMLMath.Run(
                new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("3")), new XMLMath.Denominator(new XMLMath.Text("11"))),
                new XMLMath.Text(", 5<x≤6;")
                );
            runX3 = new XMLMath.Run(new XMLMath.Text("0, x>6;"));

            runF.AppendChild(new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("3")), new XMLMath.Denominator(new XMLMath.Text("88"))));
            XMLMath.Delimiter delimiter = new XMLMath.Delimiter(
                new XMLMath.Base(new XMLMath.Text("x - 1")));
            runF.AppendChild(
                new XMLMath.Superscript()
                {
                    Base = new XMLMath.Base(delimiter),
                    SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("2"))
                });
            runF.AppendChild(new XMLMath.Text(", 1<x≤5"));
            runF.AppendChild(new XMLMath.Text(";"));

            formulaAB = new XMLMath.OfficeMath();
            formulaAB.AppendChild(new XMLMath.Text($"α = {alpha}; β = {beta}."));
            
        }

        public override void Generate(int number)
        {
            this.number = number;
            text = $"{number}. Дана плотность вероятности f(x) непрерывной случайной величины X, имеющая " +
                $"две ненулевые составляющие формулы.";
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
                    new XMLMath.Base(runX2)),
                new XMLMath.MatrixRow(
                    new XMLMath.Base(runX3))
                );

            // растягиваемые скобочки
            XMLMath.Delimiter delimiter = new XMLMath.Delimiter(
                new XMLMath.DelimiterProperties(
                    new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                    new XMLMath.BeginChar() { Val = "{" },
                    new XMLMath.EndChar() { Val = "" }),
                new XMLMath.Base(matr));

            formula.AppendChild(new XMLMath.Text("F(X) = "));
            formula.AppendChild(delimiter);

            XMLMath.Run mrunAB = new XMLMath.Run(formulaAB);
            XMLMath.Paragraph mparaAB = new XMLMath.Paragraph(mrunAB);
            Run runFormulaAB = new Run(mparaAB);

            XMLMath.OfficeMath disF = new XMLMath.OfficeMath();
            XMLMath.Run disR = new XMLMath.Run(disF);
            XMLMath.Paragraph disP = new XMLMath.Paragraph(disR);
            disF.AppendChild(new XMLMath.Nary(new XMLMath.NaryProperties(new XMLMath.LimitLocation() { Val = XMLMath.LimitLocationValues.SubscriptSuperscript })) { 
                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("-∞")),
                SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("∞")),
                Base = new XMLMath.Base(new XMLMath.Text("f(x)dx = 1"))
            });

            Paragraph para = new Paragraph();
            Run run1 = new Run(
                new Text(text),
                new CarriageReturn(),
                new Text("Требуется:"),
                new CarriageReturn(),
                new Text("1) проверить свойство ")
                );
            Run run2 = new Run(disP);
            Run run3 = new Run(
                new Text(";"),
                new CarriageReturn(),
                new Text("2) построить график f(x);"),
                new CarriageReturn(),
                new Text("3) найти функцию распределения F(x);"),
                new CarriageReturn(),
                new Text("4) найти P(α < X < β) для данных α, β;"),
                new CarriageReturn(),
                new Text("5) найти M(X), D(X), σ(X);")
                );
            para.AppendChild(run1);
            para.AppendChild(run2);
            para.AppendChild(run3);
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
                XMLMath.Matrix matr = new XMLMath.Matrix(
                new XMLMath.MatrixProperties(
                    new XMLMath.MatrixColumns(
                        new XMLMath.MatrixColumn(
                            new XMLMath.MatrixColumnProperties(
                                new XMLMath.MatrixColumnCount() { Val = 1 },
                                new XMLMath.MatrixColumnJustification() { Val = XMLMath.HorizontalAlignmentValues.Left })))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text($"0, x<-2"))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new XMLMath.Superscript()
                                {
                                    Base = new XMLMath.Base(new XMLMath.Text($"x")),
                                    SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("2"))
                                }),
                                new XMLMath.Denominator(new XMLMath.Text("54"))),
                            new XMLMath.Text("+"),
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new XMLMath.Text("2x")),
                                new XMLMath.Denominator(new XMLMath.Text("27"))),
                            new XMLMath.Text("+"),
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new XMLMath.Text("2")),
                                new XMLMath.Denominator(new XMLMath.Text("27"))),
                            new XMLMath.Text($", -2<x≤4"))),
                    new XMLMath.MatrixRow(new XMLMath.Base(
                        new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("2x")), new XMLMath.Denominator(new XMLMath.Text("9"))),
                            new XMLMath.Text("-"),
                            new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("2")), new XMLMath.Denominator(new XMLMath.Text("9"))),
                            new XMLMath.Text(", 4<x≤ "),
                            new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("11")), new XMLMath.Denominator(new XMLMath.Text("2"))),
                            new XMLMath.Text(";"))),
                    new XMLMath.MatrixRow(new XMLMath.Base(
                        new XMLMath.Text("1, x>"),
                        new XMLMath.Fraction(new XMLMath.Numerator(new XMLMath.Text("11")), new XMLMath.Denominator(new XMLMath.Text("2"))),
                        new XMLMath.Text(";")))
                    );
                formula.AppendChild(new Text("1) F(x) = "));
                formula.AppendChild(new XMLMath.Delimiter(
                    new XMLMath.DelimiterProperties(
                        new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                        new XMLMath.BeginChar() { Val = "{" },
                        new XMLMath.EndChar() { Val = "" }),
                    new XMLMath.Base(matr)));
                formula.AppendChild(new CarriageReturn());
                formula.AppendChild(new XMLMath.Text("2) P(α < X < β) = F(α) - F(β) = "));
                formula.AppendChild(new XMLMath.Text($"{GetFX27(beta) - GetFX27(alpha)}"));
                formula.AppendChild(new CarriageReturn());
                formula.AppendChild(new XMLMath.Text("3) M(x) = 2,9167; D(x) = 9,07638; σ(x) = 1,75396"));
            }
            else
            {
                XMLMath.Matrix matr = new XMLMath.Matrix(
                new XMLMath.MatrixProperties(
                    new XMLMath.MatrixColumns(
                        new XMLMath.MatrixColumn(
                            new XMLMath.MatrixColumnProperties(
                                new XMLMath.MatrixColumnCount() { Val = 1 },
                                new XMLMath.MatrixColumnJustification() { Val = XMLMath.HorizontalAlignmentValues.Left })))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text($"0, x<1"))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new XMLMath.Superscript()
                                {
                                    Base = new XMLMath.Base(new XMLMath.Text("(x-1)")),
                                    SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text("3"))
                                }),
                                new XMLMath.Denominator(new XMLMath.Text($"88"))
                                ),
                            new XMLMath.Text("1<x≤5")
                            )),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new XMLMath.Text("3x")),
                                new XMLMath.Denominator(new XMLMath.Text($"11"))
                                ),
                            new XMLMath.Text("-"),
                            new XMLMath.Fraction(
                                new XMLMath.Numerator(new XMLMath.Text("10")),
                                new XMLMath.Denominator(new XMLMath.Text($"11"))
                                ),
                            new XMLMath.Text("5<x≤6")
                            )),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(new XMLMath.Text($"1, x>6")))
                    );
                formula.AppendChild(new XMLMath.Text("F(x) = "));
                formula.AppendChild(new XMLMath.Delimiter(
                    new XMLMath.DelimiterProperties(
                        new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                        new XMLMath.BeginChar() { Val = "{" },
                        new XMLMath.EndChar() { Val = "" }),
                    new XMLMath.Base(matr)));
                formula.AppendChild(new CarriageReturn());
                formula.AppendChild(new XMLMath.Text("2) P(α < X < β) = F(α) - F(β) = "));
                formula.AppendChild(new XMLMath.Text($"{GetFX28(beta) - GetFX28(alpha)}"));
                formula.AppendChild(new CarriageReturn());
                formula.AppendChild(new XMLMath.Text($"3) M(x) = {(22 * 4 + 9) / 22}; D(x) = 0,9054; σ(x) = 0,9515"));
            }

            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text($"{number}. ");
            run.AppendChild(t);
            run.AppendChild(mpara);
            para.AppendChild(run);
            body.AppendChild(para);
        }
        private double GetFX27(double x)
        {
            double res = 0;
            if (x <= -2)
            {
                res = 0;
            }
            else if (x <= 4 && x > -2)
            {
                res = x * x / 54d + 2 * x / 27 + 2 / 27;
            }
            else if (x <= 11d/2d && x > 4)
            {
                res = 2 * x / 9 - 2 / 9;
            }
            else if (x > 11d/2d)
            {
                res = 1;
            }
            return res;
        }
        private double GetFX28(double x)
        {
            double res = 0;
            if (x <= 1)
            {
                res = 0;
            }
            else if (x <= 5 && x > 1)
            {
                res = x * x / 88d;
            }
            else if (x < 6 && x > 5)
            {
                res = 3 * x / 11d - 10d / 11d;
            }
            else if (x > 6)
            {
                res = 1;
            }
            return res;
        }
    }
}
