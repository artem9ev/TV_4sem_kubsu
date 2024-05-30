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
    internal class Exercise04 : Exercise
    {
        private string text;
        private int number;

        private double answer1, answer2, answer3;
        public Exercise04(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double pB = rand.Next(1, 6) * 0.05d + 0.5d;
            double pL = rand.Next(1, 6) * 0.05d + 0.7d;
            double qB = 1 - pB;
            double qL = 1 - pL;
            answer1 = qB * qL;
            answer2 = pB * qL + pL * qB;
            answer3 = pB * qL;
            text = $"{number}. Леночка вечером читает журнал «Бурда» с вероятностью {pB}, а журнал «Лиза» — с вероятностью {pL}. " +
                $"Какова вероятность, что сегодня вечером: а) Леночка вообще не читала эти журналы; " +
                $"б) читала, по крайней мере, один из них; в) читала только журнал «Бурда»?";

        }
        protected override void v28()
        {
            
            text = $"{number}. У бабы Глаши есть куры простых и редких пород. Вероятность снести яйцо для курицы простой породы равна 0,6, " +
                $"а редкой — 0,2. Сегодня утром баба Глаша вынесла из курятника 5 яиц. Какова вероятность, " +
                $"что большинство яиц снесены курами редких пород?";
            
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
            Text t = new Text($"{number}. a) {answer1}; б) {answer2}; в) {answer3}");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
