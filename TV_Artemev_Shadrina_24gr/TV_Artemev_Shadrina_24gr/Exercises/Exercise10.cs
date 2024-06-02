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
    internal class Exercise10 : Exercise
    {
        private string text;
        private int number;

        private float answer1, answer2;
        public Exercise10(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            
            text = $"{number}. Вероятность того, что водитель автомобиля не пристегнут ремнем безопасности, составляет 0,4. " +
                $"Какова вероятность того, что из 75 водителей, остановленных автоинспектором, пристегнуты: " +
                $"а) не менее 60; б) 65 водителей?";

        }
        protected override void v28()
        {
            
            text = $"{number}. ";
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
