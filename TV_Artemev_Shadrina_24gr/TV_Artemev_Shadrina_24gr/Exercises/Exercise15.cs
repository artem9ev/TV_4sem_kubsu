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

        private double px0, px1, px2;
        private double py0, py1;
        private bool isV27 = false;
        public Exercise15(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            px1 = rand.Next(0, 5) * 0.05d + 0.3d;
            px2 = 0.5d - px1;
            px0 = 1 - px1 - px2;
            py0 = rand.Next(0, 4) * 0.1d + 0.1d;
            py1 = 1 - py0;
        }
        protected override void v28()
        {
            px1 = rand.Next(0, 5) * 0.05d + 0.2d;
            px0 = 0.6d - px1;
            px2 = 1 - px1 - px0;
            py0 = rand.Next(0, 4) * 0.1d + 0.1d;
            py1 = 1 - py0;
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
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{-2}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{-1}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{1}")))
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
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{px1}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{px2}")))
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
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{2}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{6}"))))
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
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{py0}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{py1}"))))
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
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{1}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{4}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{6}")))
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
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{px0}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{px1}")))),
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
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{1}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{4}"))))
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
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{py0}")))),
                    new TableCell(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }), new Run(new Text($"{py1}"))))
                    ));
                body.Append(new Paragraph(new Run(table2)));
            }
        }
        public override void WriteAnswer(Body body) 
        {
            
        }
    }
}
