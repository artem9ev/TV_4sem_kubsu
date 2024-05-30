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
    internal class Exercise07 : Exercise
    {
        private string text;
        private int number;

        private double answer;
        public Exercise07(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double n0 = rand.Next(0, 3) * 10 + 50;
            double n0SV = rand.Next(0, 2) * 10 + 30;
            double n0SS = n0 - n0SV;
            double n1SS = n0SS - 5;
            double n1SV = n0SV - 6;
            text = $"{number}. Для приема зачета преподаватель подготовил {n0} задач: {n0SS} — на тему " +
                $"«Случайные события» и {n0SV} — на тему «Случайные величины». Для сдачи зачета студент должен " +
                $"решить первую случайным образом доставшуюся задачу. Какова вероятность для студента сдать зачет, " +
                $"если он знает, как решить {n1SS} задач на первую тему и {n1SV} задач — на вторую?";
            answer = n0SS * n1SS / n0 / n0SS + n0SV * n1SV / n0 / n0SV;
        }
        protected override void v28()
        {
            double h = 1d / 3d;
            double white1 = rand.Next(1, 5);
            double white2 = rand.Next(1, 5);
            double white3 = rand.Next(1, 5);
            double n1 = 1d + white1;
            double n2 = 2d + white2;
            double n3 = 3d + white3;
            text = $"{number}. В трех одинаковых по виду ящиках сидят мыши. В первом — {white1} {(white1 > 1 ? "белая" : "белые")} и одна серая, во " +
                $"втором — {white2} {(white2 > 1 ? "белая" : "белые")} и две серые, " +
                $"в третьем — {white3} {(white3 > 1 ? "белая" : "белые")} и три серые. Какова вероятность того, " +
                $"что из наугад выбранного ящика будет извлечена белая мышь?";
            answer = h * (white1 / n1 + white2 / n2 + white3 / n3);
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
