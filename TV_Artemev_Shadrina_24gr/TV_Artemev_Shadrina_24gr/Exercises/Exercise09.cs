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
    internal class Exercise09 : Exercise
    {
        private string text;
        private int number;

        private double answer;
        public Exercise09(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double gnut, n0, prav;
            gnut = rand.Next(3, 6);
            n0 = rand.Next(9, 12);
            prav = rand.Next(3, 6);
            text = $"{number}. Мальчик учится забивать гвозди, при этом у него гнется {gnut} гвоздя из {n0}. " +
                $"Какова вероятность того, что из 6 гвоздей, которые ему необходимо забить в данный момент, {prav} будут забиты правильно?";
            answer = TMath.Comb(6,(int)prav) * Math.Pow(1.0 - gnut/n0,prav) * Math.Pow(gnut / n0, 6-prav);
        }
        protected override void v28()
        {
            double k = rand.Next(2, 5);
            int n = rand.Next(4, 11);
            int m = n/2; 
            text = $"{number}. Каждое {k} поворотное реле для автомобиля при покупке его в автомагазине оказывается дефектным. " +
                $"Какова вероятность того, что при покупке {n} реле не менее половины из них качественные?";
            answer = TMath.Comb((int)n, (int)m) * Math.Pow(1.0/k,m) * Math.Pow(1-1.0/k, n-m);
        }

        public override void Generate(int number)
        {
            this.number = number;
            if (rand.Next(0, 2) == 1)
            {
                v27();
            }
            else
            {
                v28();
            }
        }
        public override void WriteQuestion(Body body)
        {
            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text(text);
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
        public override void WriteAnswer(Body body)
        {
            Paragraph para = new Paragraph();
            Run run = new Run();
            Text t = new Text($"{number}. {answer};");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
