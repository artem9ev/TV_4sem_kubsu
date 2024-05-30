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
            double pB = rand.Next(0, 5) * 0.05d + 0.5d;
            double pL = rand.Next(0, 5) * 0.05d + 0.7d;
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
            double pKarp = rand.Next(0, 5) * 0.05d + 0.3d;
            double pKarac = rand.Next(0, 5) * 0.05d + 0.7d;
            double qKarp = 1 - pKarp;
            double qKarac = 1 - pKarac;
            answer1 = pKarp * qKarac + qKarp * pKarac;
            answer2 = qKarp * pKarac;
            answer3 = qKarp * qKarac;
            text = $"{number}.Николай Петрович любит рыбачить на озере. Вероятность выловить в начале рыбалки карпа " +
                $"равна {pKarp}, а карася — {pKarac}. Какова вероятность, что в начале рыбалки: а) Николай Петрович поймал только " +
                $"одну из этих рыб; б) поймал только карася; в) ничего не поймал.";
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
