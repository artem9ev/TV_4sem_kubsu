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
    internal class Exercise08 : Exercise
    {
        private string text;
        private int number;

        private string answer;
        public Exercise08(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double pA = rand.Next(0, 5) * 0.05d + 0.4d;
            double pB = 1 - pA;
            double pBC = rand.Next(0, 4) * 0.02d + 0.78d;
            double pAC = 1 - pBC;
            text = $"{number}. Мультинациональная компания планирует выпустить на рынок новый вид товара. " +
                $"Генеральный директор предполагает, что вероятность высокого спроса на этот товар составляет {pA}, " +
                $"вероятность низкого спроса — {pB}. Было проведено маркетинговое исследование, которое предсказало плохой сбыт. " +
                $"Однако известно, что подобные исследования дают правильный прогноз не всегда, а лишь в {pBC}% случаев. " +
                $"Каким образом исследование повлияло на вероятности хорошего и плохого сбыта?";
            double ans1 = pAC * pA / (pA * pAC + pB * pBC);
            double ans2 = pBC * pB / (pA * pAC + pB * pBC);
            answer = $"pCA = {ans1}; pCB = {ans2}";
        }
        protected override void v28()
        {
            double n = rand.Next(0, 3) * 10d + 30d;
            double simply = rand.Next(0, 4) + 5d;
            double difficult = n - simply;
            text = $"{number}. На экзамене студентам предлагается {n} билетов, {simply} из которых легкие, а {difficult} — трудные. " +
                $"Два студента по очереди тянут билеты — сначала первый, затем второй. " +
                $"Второму повезло — достался легкий билет. Какова вероятность того, что и первый вытянул легкий билет?";
            double ans1 = simply * (simply - 1) / n / n - 1;
            double ans2 = simply * (simply - 1) / n / n - 1 + difficult * simply / n / n - 1;
            answer = (ans1 / ans2).ToString();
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
