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
    internal class Exercise01 : Exercise
    {
        private string text;
        private int number;

        private float answer1, answer2;
        public Exercise01(Random rand) : base(rand)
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
            int tef = rand.Next(3, 6);
            int emf = rand.Next(2, 5);
            int imek = rand.Next(2, 5);
            int mf = rand.Next(2, 5);
            int n = tef + emf + imek + mf;
            text = $"{number}. На олимпиаде по математике в десятку сильнейших попали {tef} команды теплоэнергетического факультета" +
                $" (ТЭФ), {emf} команды электромеханического факультета (ЭМФ), {imek} команды — института менеджмента и экономики " +
                $"(ИМЭК) и {mf} команда — механического факультета (МФ). Какова вероятность того, что: " +
                $"а) все призовые места будут заняты командами ТЭФа; " +
                $"б) на первом, втором и третьем месте окажутся команды ЭМФа, МФа и ИМЭКа соответственно?";
            answer1 = TMath.Comb(tef, 3) / TMath.Comb(n, 3);
            answer2 = (float)emf * mf * imek / n / (n - 1) / (n - 2);
        }

        public override void Generate(int number)
        {
            this.number = number;
            if (rand.Next(0, 2) == 1) {
                v27();
            }
            else {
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
            Text t = new Text($"{number}. a) {answer1}; б) {answer2};");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
