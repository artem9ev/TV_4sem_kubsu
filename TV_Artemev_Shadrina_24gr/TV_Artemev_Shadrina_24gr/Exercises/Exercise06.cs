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
    internal class Exercise06 : Exercise
    {
        private string text;
        private int number;

        private double answer;
        public Exercise06(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            int n1 = rand.Next(2, 5);
            int b0 = rand.Next(n1, 6);
            int m0 = rand.Next(3, 6);
            int k0 = rand.Next(3, 5);
            int n0 = b0 + m0 + k0;
            text = $"{number}. На столе в вазе лежат {b0} конфет «Белочка», {m0} конфет «Маска», {k0} конфет «Красная шапочка». " +
                $"Ребенок, не глядя, берет {n1} конфеты. Найти вероятность того, что все взятые конфеты — «Белочка».";
            answer = TMath.Comb(b0, n1) /  TMath.Comb(n0, n1);
        }
        protected override void v28() // ДОБАВИТЬ ДРОБНЫЙ ВЫВОД ОТВЕТА
        {
            double n0 = rand.Next(3, 6);
            text = $"{number}. Прибор состоит из {n0} узлов, и если один из них выходит из строя, прибор прекращает работу. " +
                $"Последовательная замена каждого узла новым производится до тех пор, пока прибор не начнет работать. " +
                $"Какова вероятность того, что придется заменить 2 узла?";
            answer = 2 / n0 / n0;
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
