using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;

namespace TV_Artemev_Shadrina_24gr
{
    internal class Exercise
    {
        private Paragraph para;
        public Paragraph Para => para;
        public Exercise(Paragraph para)
        {
            this.para = para;
        }
        public void Generate()
        {

        }
    }
}
