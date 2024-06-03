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

        private XMLMath.Run runF;
        private XMLMath.Run runX1;
        private XMLMath.Run runX2;
        private XMLMath.Run runX3;
        private XMLMath.OfficeMath formulaAB;
        private float answer1, answer2;
        public Exercise18(Random rand) : base(rand)
        {
            
        }
        protected override void v27()
        {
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
            formulaAB.AppendChild(new XMLMath.Text("α = -1; β = 10."));
        }
        protected override void v28()
        {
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
            formulaAB.AppendChild(new XMLMath.Text("α = 0; β = 4."));
        }

        public override void Generate(int number)
        {
            this.number = number;
            text = $"{number}. Дана плотность вероятности f(x) непрерывной случайной величины X, имеющая " +
                $"две ненулевые составляющие формулы.";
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
            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text($"{number}. a) {answer1};    б) {answer2};");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
