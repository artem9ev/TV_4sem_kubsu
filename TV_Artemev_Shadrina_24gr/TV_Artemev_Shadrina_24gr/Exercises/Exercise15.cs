using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;

namespace TV_Artemev_Shadrina_24gr
{
    internal class Exercise15 : Exercise
    {
        private int number;

        private double[] px;
        private double[] x;
        private double[] py;
        private double[] y;
        private bool isV27 = false;
        private double[] pz1;
        private double[] pz2;
        private double[] z1;
        private double[] z2;
        public Exercise15(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            z1 = new double[6];
            z2 = new double[6];
            pz1 = new double[6];
            pz2 = new double[6];
            px = new double[3];
            x = new double[3];
            py = new double[2];
            y = new double[2];
            x[0] = -2;
            x[1] = -1;
            x[2] = 1;
            y[0] = 2;
            y[1] = 6;
            px[1] = rand.Next(0, 5) * 0.05d + 0.3d;
            px[2] = 0.5d - px[1];
            px[0] = 1 - px[1] - px[2];
            py[0] = rand.Next(0, 4) * 0.1d + 0.1d;
            py[1] = 1 - py[0];
        }
        protected override void v28()
        {
            z1 = new double[6];
            z2 = new double[6];
            pz1 = new double[6];
            pz2 = new double[6];
            px = new double[3];
            x = new double[3];
            py = new double[2];
            y = new double[2];
            x[0] = 1;
            x[1] = 4;
            x[2] = 6;
            y[0] = 1;
            y[1] = 4;
            px[1] = rand.Next(0, 5) * 0.05d + 0.2d;
            px[0] = 0.6d - px[1];
            px[2] = 1 - px[1] - px[0];
            py[0] = rand.Next(0, 4) * 0.1d + 0.1d;
            py[1] = 1 - py[0];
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
        public override void WriteQuestion(Body body) // Я ПРОСТО ХОЧУ УМЕРЕТЬ СЧАСТЛИВЫМ
        {
            body.AppendChild(new Paragraph(new Run(new Text($"{number}. Независимые случайные величины X и Y заданы таблицами распределений. "))));
            body.AppendChild(new Paragraph(new Run(new Text("Найти:"))));
            body.AppendChild(new Paragraph(
                new Run(
                    new Text("1) M(X), M(Y), D(X), D(Y);"),
                    new CarriageReturn(),
                    new Text("2) таблицы распределения случайных величин ")
                    ),
                new Run(new XMLMath.Paragraph(new XMLMath.Run(
                    new XMLMath.OfficeMath(
                        new XMLMath.Subscript()
                        {
                            Base = new XMLMath.Base(new XMLMath.Text("Z")),
                            SubArgument = new XMLMath.SubArgument(new XMLMath.Text("1"))
                        },
                        new XMLMath.Text("=2X+Y, "),
                        new XMLMath.Subscript()
                        {
                            Base = new XMLMath.Base(new XMLMath.Text("Z")),
                            SubArgument = new XMLMath.SubArgument(new XMLMath.Text("2"))
                        },
                        new XMLMath.Text("=X*X")
                        )
                    ))),
                new Run(
                    new Text(";"),
                    new CarriageReturn(),
                    new Text("3) ")
                    ),
                new Run(new XMLMath.Paragraph(new XMLMath.Run(
                    new XMLMath.OfficeMath(
                        new XMLMath.Text(" M("),
                        new XMLMath.Subscript()
                        {
                            Base = new XMLMath.Base(new XMLMath.Text("Z")),
                            SubArgument = new XMLMath.SubArgument(new XMLMath.Text("1"))
                        },
                        new XMLMath.Text("), M("),
                        new XMLMath.Subscript()
                        {
                            Base = new XMLMath.Base(new XMLMath.Text("Z")),
                            SubArgument = new XMLMath.SubArgument(new XMLMath.Text("2"))
                        },
                        new XMLMath.Text("), D("),
                        new XMLMath.Subscript()
                        {
                            Base = new XMLMath.Base(new XMLMath.Text("Z")),
                            SubArgument = new XMLMath.SubArgument(new XMLMath.Text("1"))
                        },
                        new XMLMath.Text("), D("),
                        new XMLMath.Subscript()
                        {
                            Base = new XMLMath.Base(new XMLMath.Text("Z")),
                            SubArgument = new XMLMath.SubArgument(new XMLMath.Text("2"))
                        },
                        new XMLMath.Text(") ")
                        )
                    ))),
                new Run(new Text("непосредственно по таблицам распределений и на основании свойств математического ожидания и дисперсии."))
                ));
            if (isV27)
            {
                // Добавляем таблицу 1
                Table table1 = new Table(new TableProperties(
                    new TableBorders(
                        new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
                    ),
                    new TableWidth() { Width = "1700", Type = TableWidthUnitValues.Pct }
                ));
                table1.AppendChild(new TableRow(
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(
                        new XMLMath.Paragraph(new XMLMath.Run(
                            new XMLMath.OfficeMath(new XMLMath.Subscript() {
                                Base = new XMLMath.Base(new XMLMath.Text("x")),
                                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("i"))
                            })))
                        ))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{x[0]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{x[1]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{x[2]}")))
                    )));
                table1.AppendChild(new TableRow(
                     new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(
                        new XMLMath.Paragraph(new XMLMath.Run(
                            new XMLMath.OfficeMath(new XMLMath.Subscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text("p")),
                                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("i"))
                            })))
                        ))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"p")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{px[1]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{px[2]}")))
                    )));
                body.Append(new Paragraph(new Run(table1)));

                // Добавляем таблицу 2
                Table table2 = new Table(new TableProperties(
                    new TableBorders(
                        new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
                    ),
                    new TableWidth() { Width = "1000", Type = TableWidthUnitValues.Pct }
                ));
                table2.AppendChild(new TableRow(
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(
                        new XMLMath.Paragraph(new XMLMath.Run(
                            new XMLMath.OfficeMath(new XMLMath.Subscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text("y")),
                                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("i"))
                            })))
                        ))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{y[0]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{y[1]}"))))
                    ));
                table2.AppendChild(new TableRow(
                     new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(
                        new XMLMath.Paragraph(new XMLMath.Run(
                            new XMLMath.OfficeMath(new XMLMath.Subscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text("p")),
                                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("i"))
                            })))
                        ))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{py[0]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{py[1]}"))))
                    ));
                body.Append(new Paragraph(new Run(table2)));
            }
            else // ================================================================================================================
            {
                // Добавляем таблицу 1
                Table table1 = new Table(new TableProperties(
                    new TableBorders(
                        new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
                    ),
                    new TableWidth() { Width = "1700", Type = TableWidthUnitValues.Pct }
                ));
                table1.AppendChild(new TableRow(
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(
                        new XMLMath.Paragraph(new XMLMath.Run(
                            new XMLMath.OfficeMath(new XMLMath.Subscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text("x")),
                                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("i"))
                            })))
                        ))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{x[0]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{x[1]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{x[2]}")))
                    )));
                table1.AppendChild(new TableRow(
                     new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(
                        new XMLMath.Paragraph(new XMLMath.Run(
                            new XMLMath.OfficeMath(new XMLMath.Subscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text("p")),
                                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("i"))
                            })))
                        ))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{px[0]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{px[1]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"p")))
                    )));
                body.Append(new Paragraph(new Run(table1)));

                // Добавляем таблицу 2
                Table table2 = new Table(new TableProperties(
                    new TableBorders(
                        new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
                    ),
                    new TableWidth() { Width = "1000", Type = TableWidthUnitValues.Pct }
                ));
                table2.AppendChild(new TableRow(
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(
                        new XMLMath.Paragraph(new XMLMath.Run(
                            new XMLMath.OfficeMath(new XMLMath.Subscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text("y")),
                                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("i"))
                            })))
                        ))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{y[0]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{y[1]}"))))
                    ));
                table2.AppendChild(new TableRow(
                     new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(
                        new XMLMath.Paragraph(new XMLMath.Run(
                            new XMLMath.OfficeMath(new XMLMath.Subscript()
                            {
                                Base = new XMLMath.Base(new XMLMath.Text("p")),
                                SubArgument = new XMLMath.SubArgument(new XMLMath.Text("i"))
                            })))
                        ))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{py[0]}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{py[1]}"))))
                    ));
                body.Append(new Paragraph(new Run(table2)));
            }
        }
        public override void WriteAnswer(Body body) 
        {
            double MX = x[0] * px[0] + x[1] * px[1] + x[2] * px[2];
            double MY = y[0] * py[0] + y[1] * py[1];
            double DX = x[0] * x[0] * px[0] + x[1] * x[1] * px[1] + x[2] * x[2] * px[2] - MX * MX;
            double DY = y[0] * y[0] * py[0] + y[1] * y[1] * py[1] - MY * MY;
            body.AppendChild(new Paragraph(new Run(
                    new Text($"{number}. 1) M(X) = {MX}; M(Y) = {MY}"),
                    new CarriageReturn(),
                    new Text($"D(X) = {DX}; D(Y) = {DY}")
                    )));
            for (int i = 0; i < 3; i++)
            {
                for (int k = 0; k < 2; k++)
                {
                    z1[i * 2 + k] = 2 * x[i] + y[k];
                    z2[i * 2 + k] = x[i] * y[k];
                    pz1[i * 2 + k] = px[i] * py[k];
                    pz2[i * 2 + k] = px[i] * py[k];
                }
            }
            body.AppendChild(new Paragraph(new Run(new Text("2.1) "), new XMLMath.Paragraph(new XMLMath.Run(new XMLMath.OfficeMath(
                new XMLMath.Subscript() { 
                    Base = new XMLMath.Base(new XMLMath.Text(" Z")),
                    SubArgument = new XMLMath.SubArgument(new  XMLMath.Text("1"))
                },
                new XMLMath.Text("=2x+y")
                ))))));

            // Добавляем таблицу z = 2x + y
            Table table1 = new Table(new TableProperties(
                new TableBorders(
                    new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
                ),
                new TableWidth() { Width = "2600", Type = TableWidthUnitValues.Pct }
            ));
            table1.AppendChild(GetTableRow(ref x, "x", "i", 3));
            table1.AppendChild(GetTableRow(ref px, "px", "i", 3));
            table1.AppendChild(GetTableRow(ref y, "y", "i", 2));
            table1.AppendChild(GetTableRow(ref py, "py", "i", 2));
            table1.AppendChild(GetTableRow(ref z1, "z", "1", 6));
            table1.AppendChild(GetTableRow(ref pz1, "pz", "1i", 6));

            body.AppendChild(new Paragraph(new Run(table1)));

            body.AppendChild(new Paragraph(new Run(new Text("2.2) "), new XMLMath.Paragraph(new XMLMath.Run(new XMLMath.OfficeMath(
                new XMLMath.Subscript()
                {
                    Base = new XMLMath.Base(new XMLMath.Text(" Z")),
                    SubArgument = new XMLMath.SubArgument(new XMLMath.Text("2"))
                },
                new XMLMath.Text("=x*y")
                ))))));
            // Добавляем таблицу z = x * y
            Table table2 = new Table(new TableProperties(
                new TableBorders(
                    new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
                ),
                new TableWidth() { Width = "2600", Type = TableWidthUnitValues.Pct }
            ));
            table2.AppendChild(GetTableRow(ref x, "x", "i", 3));
            table2.AppendChild(GetTableRow(ref px, "px", "i", 3));
            table2.AppendChild(GetTableRow(ref y, "y", "i", 2));
            table2.AppendChild(GetTableRow(ref py, "py", "i", 2));
            table2.AppendChild(GetTableRow(ref z2, "z", "2", 6));
            table2.AppendChild(GetTableRow(ref pz2, "pz", "2i", 6));

            body.AppendChild(new Paragraph(new Run(table2)));

            double MZ1 = 0;
            double MZ2 = 0;
            double DZ1 = 0;
            double DZ2 = 0;
            for (int i = 0; i < 6; i++)
            {
                MZ1 += z1[i] * pz1[i];
                MZ2 += z2[i] * pz2[i];
                DZ1 += z1[i] * z1[i] * pz1[i];
                DZ2 += z2[i] * z2[i] * pz2[i];
            }
            DZ1 -= MZ1 * MZ1;
            DZ2 -= MZ2 * MZ2;
            body.AppendChild(new Paragraph(new Run(
                    new Text($"3) M(Z1) = {MZ1}; M(Z2) = {MZ2}"),
                    new CarriageReturn(),
                    new Text($"D(Z1) = {DZ1}; D(Z2) = {DZ2}")
                    )));
        }

        private TableRow GetTableRow(ref double[] ar, string e, string index, int del = 1)
        {
            TableRow row = new TableRow(new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }),
               new Run(new XMLMath.Paragraph(new XMLMath.Run(new XMLMath.OfficeMath(new XMLMath.Subscript()
               {
                   Base = new XMLMath.Base(new XMLMath.Text(e)),
                   SubArgument = new XMLMath.SubArgument(new XMLMath.Text(index))
               })))))));
            for (int i = 0; i < 6; i++)
            {
                row.AppendChild(new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }),
                    new Run(new Text($"{ar[i % del]}")))));
            }
            return row;
        }
    }
}
