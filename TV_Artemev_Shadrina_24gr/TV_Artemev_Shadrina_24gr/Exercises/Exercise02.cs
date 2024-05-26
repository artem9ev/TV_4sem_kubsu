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
    internal class Exercise02 : Exercise
    {
        private string text;
        private int number;

        private float answer1, answer2;
        public Exercise02(Random rand) : base(rand)
        {

        }
        protected override void v27()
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
        protected override void v28()
        {
            int yabl0 = rand.Next(4, 7);
            int grush0 = rand.Next(4, 7);
            int apel0 = rand.Next(4, 7);
            int n0 = yabl0 + grush0 + apel0;
            int n1 = rand.Next(4, 7);
            int yabl1 = rand.Next(1, 4);
            int grush1 = n1 - yabl1;
            int yabl2 = 1, apel2 = 1, grush2 = n1 - 2;
            text = $"{number}. В корзине лежат {yabl0} яблок, {grush0} груш и {apel0} апельсина. Наташа наугад вынимает {n1} фрукта. " +
                $"Какова вероятность, что среди них: а) {yabl1} яблока и {grush1} груши; б) яблоко, апельсин и {grush2} груши?";
            answer1 = TMath.Comb(yabl0, yabl1) * TMath.Comb(grush0, grush1) / TMath.Comb(n0, n1);
            answer2 = TMath.Comb(yabl0, yabl2) * TMath.Comb(apel0, apel2) * TMath.Comb(grush0, grush2) / TMath.Comb(n0, n1);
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
