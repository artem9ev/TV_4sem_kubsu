using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Xml.Linq;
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

        public string SavingQuestionsPath{ get { return savingQuestionsPath; } set { savingQuestionsPath = value; } }
        public string SavingAnswersPath{ get { return savingAnswersPath; } set { savingAnswersPath = value; } }

        public FileCreator()
        {
            random = new Random();
            savingQuestionsPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\\default_v.docx";
            savingAnswersPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\\default_v_ответы.docx";
        }
        public void CreateWordDoc(ref CheckedListBox checkedEx, int varCount)
        {
            List<Exercise> listEx = new List<Exercise>();

            if (checkedEx.GetItemChecked(0))
            {
                listEx.Add(new Exercise01(random));
            }
            if (checkedEx.GetItemChecked(1))
            {
                listEx.Add(new Exercise02(random));
            }
            if (checkedEx.GetItemChecked(2))
            {
                listEx.Add(new Exercise03(random));
            }
            if (checkedEx.GetItemChecked(3))
            {
                listEx.Add(new Exercise04(random));
            }
            if (checkedEx.GetItemChecked(4))
            {
                listEx.Add(new Exercise05(random));
            }
            if (checkedEx.GetItemChecked(5))
            {
                listEx.Add(new Exercise06(random));
            }
            if (checkedEx.GetItemChecked(6))
            {
                listEx.Add(new Exercise07(random));
            }
            if (checkedEx.GetItemChecked(7))
            {
                listEx.Add(new Exercise08(random));
            }
            if (checkedEx.GetItemChecked(8))
            {
                listEx.Add(new Exercise09(random));
            }
            if (checkedEx.GetItemChecked(9))
            {
                listEx.Add(new Exercise10(random));
            }
            if (checkedEx.GetItemChecked(10))
            {
                listEx.Add(new Exercise11(random));
            }
            if (checkedEx.GetItemChecked(11))
            {
                listEx.Add(new Exercise12(random));
            }
            if (checkedEx.GetItemChecked(12))
            {
                listEx.Add(new Exercise13(random));
            }
            if (checkedEx.GetItemChecked(13))
            {
                listEx.Add(new Exercise14(random));
            }
            if (checkedEx.GetItemChecked(14))
            {
                listEx.Add(new Exercise15(random));
            }
            if (checkedEx.GetItemChecked(15))
            {
                listEx.Add(new Exercise16(random));
            }
            if (checkedEx.GetItemChecked(16))
            {
                listEx.Add(new Exercise17(random));
            }
            if (checkedEx.GetItemChecked(17))
            {
                listEx.Add(new Exercise18(random));
            }
            if (checkedEx.GetItemChecked(18))
            {
                listEx.Add(new Exercise19(random));
            }
            if (checkedEx.GetItemChecked(19))
            {
                listEx.Add(new Exercise20(random));
            }
            if (checkedEx.GetItemChecked(20))
            {
                listEx.Add(new Exercise21(random));
            }

            Body answersBody = new Body();
            // TODO: Здесь сохроняем доки
            using (WordprocessingDocument doc = WordprocessingDocument.Create(savingQuestionsPath,
                DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();

                Body questionsBody = mainPart.Document.AppendChild(new Body());

                // TODO: здесь генерим задачи
                int varNumber = 1;
                for (int i = 0; i < varCount; i++)
                {
                    int exNumber = 1;
                    questionsBody.AppendChild(new Paragraph(new Run(new Text($"Вариант {varNumber}:"))));
                    answersBody.AppendChild(new Paragraph(new Run(new Text($"Вариант {varNumber}:"))));
                    foreach (Exercise ex in listEx)
                    {
                        ex.Generate(exNumber);
                        ex.WriteQuestion(questionsBody);
                        ex.WriteAnswer(answersBody);
                        exNumber++;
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
        private void AddSubSupElement(XMLMath.OfficeMath formula, string elem, string sub, string sup)
        {
            XMLMath.SubSuperscript ss_script = new XMLMath.SubSuperscript();
            ss_script.Base = new XMLMath.Base(new Text(elem));
            ss_script.SubArgument = new XMLMath.SubArgument(new Text(sub));
            ss_script.SuperArgument = new XMLMath.SuperArgument(new Text(sup));
            formula.AppendChild(ss_script);
        }
    }
}
