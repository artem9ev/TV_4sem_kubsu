using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;

namespace TV_Artemev_Shadrina_24gr
{
    internal class FileCreator
    {
        private string savingQuestionsPath;
        private string savingAnswersPath;
        private Random random;
        private List<Exercise> allExList;

        public string SavingQuestionsPath{ get { return savingQuestionsPath; } set { savingQuestionsPath = value; } }
        public string SavingAnswersPath{ get { return savingAnswersPath; } set { savingAnswersPath = value; } }

        public FileCreator()
        {
            savingQuestionsPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\\default_v.docx";
            savingAnswersPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\\default_v_ответы.docx";
            random = new Random();
            allExList = new List<Exercise>
            {
                new Exercise01(random),
                new Exercise02(random),
                new Exercise03(random),
                new Exercise04(random),
                new Exercise05(random),
                new Exercise06(random),
                new Exercise07(random),
                new Exercise08(random),
                new Exercise09(random),
                new Exercise10(random),
                new Exercise11(random),
                new Exercise12(random),
                new Exercise13(random),
                new Exercise14(random),
                new Exercise15(random),
                new Exercise16(random),
                new Exercise17(random),
                new Exercise18(random),
                new Exercise19(random),
                new Exercise20(random),
                new Exercise21(random)
            };
        }
        public void CreateWordDoc(ref CheckedListBox checkedExs, int varCount)
        {
            List<Exercise> exList = new List<Exercise>();

            foreach(int checkedIndex in checkedExs.CheckedIndices)
            {
                exList.Add(allExList[checkedIndex]);
            }

            Body answersBody = new Body();
            // Здесь сохроняем доки
            using (WordprocessingDocument doc = WordprocessingDocument.Create(savingQuestionsPath,
                DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();

                Body questionsBody = mainPart.Document.AppendChild(new Body());

                /*                // Создание экземпляра класса NumberingDefinitionsPart
                                NumberingDefinitionsPart numberingPart = mainPart.AddNewPart<NumberingDefinitionsPart>("numbering");

                                // Создание определения абстрактного номера
                                NumberingInstance numberingInstance = new NumberingInstance() { NumberID = 1 };
                                AbstractNum abstractNum = new AbstractNum() { AbstractNumberId = 0 };
                                Level level = new Level() { 
                                    LevelIndex = 0, 
                                    StartNumberingValue = new StartNumberingValue() { Val = 1 }, 
                                    NumberingFormat = new NumberingFormat() { Val = NumberFormatValues.Decimal } };
                                abstractNum.Append(level);

                                numberingInstance.AppendChild(new LevelOverride(new StartOverrideNumberingValue() { Val = 1 }) { LevelIndex = 0 });

                                // Добавление определения абстрактного номера в часть документа
                                numberingPart.Numbering = new Numbering();
                                numberingPart.Numbering.Append(abstractNum);
                                numberingPart.Numbering.Append(numberingInstance);


                                for (int i = 1; i <= 3; i++)
                                {
                                    Paragraph paragraph = new Paragraph(
                                        new ParagraphProperties(
                                            new NumberingProperties(
                                                new NumberingLevelReference() { Val = 0 }, 
                                                new NumberingId() { Val = i })), 
                                        new Run(new Text($"Элемент {i}")));
                                    answersBody.AppendChild(paragraph);
                                }*/

                // Добавляем таблицу
                Table table = new Table();

                TableProperties tableProperties = new TableProperties(
                    new TableBorders(
                        new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                        new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                        new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                        new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                        new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                        new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 }
                    )
                );

                table.AppendChild(tableProperties);

                TableRow headerRow = new TableRow();
                headerRow.Append(
                    new TableCell(new Paragraph(new Run(new Text("Header1")))),
                    new TableCell(new Paragraph(new Run(new Text("Header2")))
                ));
                table.Append(headerRow);

                TableRow dataRow = new TableRow();
                dataRow.Append(
                    new TableCell(new TableCellProperties(new VerticalMerge() { Val = MergedCellValues.Restart }), new Paragraph(new Run(new Text("1")))),
                    new TableCell(new TableCellProperties(new VerticalMerge() { Val = MergedCellValues.Restart }), new Paragraph(new Run(new Text("2")))),
                    new TableCell(new TableCellProperties(new VerticalMerge() { Val = MergedCellValues.Restart }), new Paragraph(new Run(new Text("3")))),
                    new TableCell(new TableCellProperties(new VerticalMerge() { Val = MergedCellValues.Restart }), new Paragraph(new Run(new Text("4")))
                ));
                table.Append(dataRow);

                questionsBody.Append(table);

                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
                XMLMath.Run mrun = new XMLMath.Run(formula);
                XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);
                Run run = new Run(mpara);

                // матричка
                XMLMath.Matrix matr = new XMLMath.Matrix(
                    new XMLMath.MatrixProperties(
                        new XMLMath.MatrixColumns(
                            new XMLMath.MatrixColumn(
                                new XMLMath.MatrixColumnProperties(
                                    new XMLMath.MatrixColumnCount() { Val = 1 },
                                    new XMLMath.MatrixColumnJustification() { Val = XMLMath.HorizontalAlignmentValues.Left })))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new XMLMath.Run(new Text("≥≤αβσ⋅𝝅∆")))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new XMLMath.Run(new Text("2")))),
                    new XMLMath.MatrixRow(
                        new XMLMath.Base(
                            new XMLMath.Run(new Text("3"))))
                    );

                // растягиваемые скобочки
                XMLMath.Delimiter delimiter = new XMLMath.Delimiter(
                    new XMLMath.DelimiterProperties(
                        new XMLMath.Shape() { Val = XMLMath.ShapeDelimiterValues.Match },
                        new XMLMath.BeginChar() { Val = "{"},
                        new XMLMath.EndChar() { Val = ""}),
                    new XMLMath.Base(matr));


                formula.AppendChild(delimiter);

                questionsBody.AppendChild(new Paragraph(run));

                // здесь генерим задачи
                int varNumber = 1;
                for (int i = 0; i < varCount; i++)
                {
                    int exNumber = 1;
                    Run varRun1 = new Run(new RunProperties(new Bold()), new Text($"Вариант {varNumber}:"));
                    Run varRun2 = new Run(new RunProperties(new Bold()), new Text($"Вариант {varNumber}:"));
                    questionsBody.AppendChild(new Paragraph(varRun1));
                    answersBody.AppendChild(new Paragraph(varRun2));
                    Console.WriteLine($"Вариант: {varNumber}");
                    foreach (Exercise ex in exList)
                    {
                        ex.Generate(exNumber);
                        ex.WriteQuestion(questionsBody);
                        ex.WriteAnswer(answersBody);
                        exNumber++;
                    }
                    if (i + 1 < varCount)
                    {
                        SectionProperties sectionProps = new SectionProperties();
                        SectionType sectionType = new SectionType() { Val = SectionMarkValues.NextPage };
                        sectionProps.Append(sectionType);
                        Paragraph para = new Paragraph(new ParagraphProperties(sectionProps));
                        questionsBody.Append(para);
                    }
                    varNumber++;
                }
            }
            Console.WriteLine("Варианты сохранены!");
            using (WordprocessingDocument doc = WordprocessingDocument.Create(savingAnswersPath,
                DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document(answersBody);
            }
            Console.WriteLine("Ответы сохранены!");
        }
    }
}
