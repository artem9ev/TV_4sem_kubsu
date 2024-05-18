using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Interop;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;

namespace TV_Artemev_Shadrina_24gr
{
    internal class FileCreator
    {
        private string _savingPath;
        private RunProperties _runProperties;
        private XMLMath.RunProperties _mathProperties;

        public string SavingPath{ get { return _savingPath; } set { _savingPath = value; } }

        public FileCreator()
        {
            _savingPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\\default_v.docx";
            _runProperties = new RunProperties();
            _mathProperties = new XMLMath.RunProperties();
        }
        public void CreateWordDoc(string filepath, string msg)
        {
            using (WordprocessingDocument doc = WordprocessingDocument.Create(filepath,
                DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                // Add a main document part. 
                MainDocumentPart mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();

                Body body = mainPart.Document.AppendChild(new Body());

                TopicFirst topicFirst = new TopicFirst(body);
                topicFirst.Generate();

                /*Paragraph para = new Paragraph();
                Run run = new Run(_runProperties);*/

                // добавление формулы
                /*XMLMath.Paragraph math_para = new XMLMath.Paragraph();
                XMLMath.Run math_run = new XMLMath.Run(_mathProperties);
                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();*/

                // Добавление функции к объекту OfficeMath

                // пример добавления элемента формулы с индексом и степенью
                //AddSubSupElement(formula, msg, "индекс", "степень");

                //math_formula.AppendChild(ss_script);
                /*math_run.AppendChild(formula);

                math_para.AppendChild(math_run);
                para.AppendChild(math_para);

                body.AppendChild(para);*/
            }
            Console.WriteLine("File saved!");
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
