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
    internal class Exercise19 : Exercise
    {
        private string text;
        private int number;

        private float answer1, answer2;
        public Exercise19(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            int min = 2;
            int max = 5;
            int numRyab, numYabl, numVish;
            numRyab = rand.Next(min, max);
            numYabl = rand.Next(min, max);
            numVish = numRyab;
            text = $"{number}. Садовод решил посадить вдоль дорожки к дому в ряд {numRyab} рябины, {numYabl} яблони и {numVish} вишни. " +
                $"Он подготовил саженцы и выкопал ямы для посадки. Пока садовод отдыхал, его племянник, решив помочь дяде, " +
                $"посадил деревца, не зная нужной последовательности. Какова вероятность, что: а) посадка окажется точно такой, " +
                $"какой ее задумал дядя; б) на своих местах окажутся только яблони?";
            float fact = TMath.Fact(numRyab) * TMath.Fact(numYabl) * TMath.Fact(numVish);
            answer1 = fact * fact / TMath.Fact(numRyab + numYabl + numVish);
            answer2 = answer1;
        }
        protected override void v28()
        {
            int n0 = rand.Next(6, 10);
            int chernik1 = n0 - 4;
            int chernik2 = rand.Next(4, 6);
            int cgush = n0 - chernik2;
            text = $"{number}. В киоске продаются стаканчики мороженого разных видов: шоколадное, пломбир, а также с наполнителями " +
                $"из карамели, вареной сгущенки, черники. Студент для себя и своих друзей покупает наугад {n0} стаканчиков мороженого. " +
                $"Какова вероятность, что он купил: а) 2 пломбира, 2 шоколадных и {chernik1} с черникой; " +
                $"б) {chernik2} стаканчика с черничным наполнителем и {cgush} с вареной сгущенкой?";
            answer1 = 4f * chernik1 / 125f;
            answer2 = chernik2 * cgush / 25f;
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
            Text t = new Text($"{number}. a) {answer1};    б) {answer2};");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
