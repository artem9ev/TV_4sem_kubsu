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
    internal class Exercise05 : Exercise
    {
        private string text;
        private int number;

        private double answer;
        public Exercise05(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double pPr = rand.Next(0, 5) * 0.05d + 0.5d;
            double pRed = rand.Next(0, 5) * 0.05d + 0.1d;
            int n = rand.Next(5, 8);
            int nRed = n / 2 + 1;
            text = $"{number}. У бабы Глаши есть куры простых и редких пород. Вероятность снести яйцо для курицы простой породы " +
                $"равна {pPr}, а редкой — {pRed}. Сегодня утром баба Глаша вынесла из курятника {n} яиц. Какова вероятность, " +
                $"что большинство яиц снесены курами редких пород?";
            answer = Math.Pow(pRed, pRed) * Math.Pow(pPr, (n - nRed));
        }
        protected override void v28()
        {
            double pS = rand.Next(0, 5) * 0.05d + 0.4d;
            double pM = rand.Next(0, 5) * 0.05d + 0.5d;
            int n = rand.Next(4, 7);
            int nM = n / 2 + 1;
            text = $"{number}. Саша и Миша собирают вкладыши от жевательной резинки. Мама Саши покупает ему нужную жевательную резинку " +
                $"с вероятностью {pS}, а мама Миши — с вероятностью {pM}. Через некоторое время оказалось, что у ребят {n} новых вкладыша. " +
                $"Какова вероятность, что большинство из них Мишины?";
            answer = Math.Pow(pM, nM) * Math.Pow(pS, (n - nM));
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
