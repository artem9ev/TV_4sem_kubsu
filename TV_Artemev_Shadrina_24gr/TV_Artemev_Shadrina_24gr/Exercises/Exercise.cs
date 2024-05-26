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
    internal abstract class Exercise
    {
        protected Random rand;
        public Exercise(Random rand)
        {
            this.rand = rand;
        }

        protected abstract void v27();
        protected abstract void v28();
        public abstract void Generate(int number);
        public abstract void WriteQuestion(Body body);
        public abstract void WriteAnswer(Body body);
    }
}
