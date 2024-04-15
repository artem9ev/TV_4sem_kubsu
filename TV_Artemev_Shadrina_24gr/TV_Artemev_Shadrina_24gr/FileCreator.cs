using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aspose.Words;
using Aspose.Words.Saving;

namespace TV_Artemev_Shadrina_24gr
{
    internal class FileCreator
    {
        private Document _doc;
        private DocumentBuilder _builder;
        private string _desctopPath;

        public FileCreator()
        {
            _desctopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        public void CreateNewWord(string str, string name)
        {
            _doc = new Document();
            _builder = new DocumentBuilder(_doc);

            _builder.Writeln(str);

            SaveOutputParameters s = _doc.Save($"{_desctopPath}\\{name}.docx");
            Console.WriteLine($"saved file: {_desctopPath}\\{name}.docx");
        }
    }
}
