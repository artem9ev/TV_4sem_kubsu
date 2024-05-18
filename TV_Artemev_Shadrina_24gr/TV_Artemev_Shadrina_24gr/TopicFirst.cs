using DocumentFormat.OpenXml.Office2016.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;
using System.Runtime.CompilerServices;

namespace TV_Artemev_Shadrina_24gr
{
    internal class TopicFirst : Topic
    {
        public TopicFirst(Body body) : base(body)
        {

        }
        public new void Generate()
        {
            Paragraph para = new Paragraph();
            Ex1v27 ex1v27 = new Ex1v27(para);

        }
    }
}
