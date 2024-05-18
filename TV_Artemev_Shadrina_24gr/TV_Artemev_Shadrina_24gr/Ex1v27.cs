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
    internal class Ex1v27 : Exercise
    {
        private int min = 2;
        private int max = 4;
        private int numRyab, numYabl, numVish;
        public Ex1v27(Paragraph para) : base(para) 
        { 
        
        }
        public new void Generate()
        {
            Random random = new Random();
            numRyab = random.Next(min, max);
            numYabl = random.Next(min, max);
            numVish = random.Next(min, max);
            Run run = new Run();
            Text ex = new Text();
            ex.Text = $"Садовод решил посадить вдоль дорожки к дому в ряд {numRyab} рябины, {numYabl} яблони и {numVish} вишни. " +
                $"Он подготовил саженцы и выкопал ямы для посадки. Пока садовод отдыхал, его племянник, решив помочь дяде, " +
                $"посадил деревца, не зная нужной последовательности. Какова вероятность, что: а) посадка окажется точно такой, " +
                $"какой ее задумал дядя; б) на своих местах окажутся только яблони?";
            run.AppendChild(ex);
            Para.AppendChild(run);
        }
    }
}
