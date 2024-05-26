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
    internal class Exercise03 : Exercise
    {
        private string text1;
        private string text2;
        private int number;

        private float answer1, answer2;
        private int n1;
        private bool isV27 = false;
        public Exercise03(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            isV27 = true;
            n1 = rand.Next(2, 5);
            text1 = $"{number}. По танку стреляют {n1} орудия. Рассмотрим события: ";
            text2 = $" — промахнулся расчет i-го орудия (i = 1, 2, 3, 4). " +
                $"В алгебре событий выразить: A — попали все {n1} орудия; B — промахнулись, по крайней мере, {n1 - 1} орудия; " +
                $"C — был хотя бы 1 промах.";

        }
        protected override void v28()
        {

            text1 = $"{number}. Опыт состоит в бросании двух монет. Рассматриваются следующие события: A — появление герба на первой монете; " +
                $"D — появление решки на второй монете; E — появление двух гербов. Определите, каким событиям данного списка " +
                $"равносильны следующие события: а) D∩E; б) A∪E.";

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
            if (isV27)
            {
                Text t1 = new Text(text1);
                Text t2 = new Text(text2);
                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
                XMLSpecial.AddSubElement(formula, "A", "i");
                run.AppendChild(t1);
                run.AppendChild(formula);
                run.AppendChild(t2);
            }
            else
            {

            }
            para.AppendChild(run);
            body.AppendChild(para);
        }
        public override void WriteAnswer(Body body)
        {
            Paragraph para = new Paragraph();
            Run run = new Run();
            if (isV27)
            {
                Text t1 = new Text($"{number}. ");
                XMLMath.OfficeMath formula1 = new XMLMath.OfficeMath();
                XMLMath.OfficeMath formula2 = new XMLMath.OfficeMath();
                XMLMath.OfficeMath formula3 = new XMLMath.OfficeMath();
                switch (n1)
                {
                    case 4:
                        formula1.AppendChild(new XMLMath.Text("A = "));
                        XMLSpecial.AddSubElement(formula1, "¬A", "1");
                        XMLSpecial.AddSubElement(formula1, "¬A", "2");
                        XMLSpecial.AddSubElement(formula1, "¬A", "3");
                        XMLSpecial.AddSubElement(formula1, "¬A", "4");

                        formula2.AppendChild(new XMLMath.Text("B = "));
                        XMLSpecial.AddSubElement(formula2, "¬A", "1");
                        XMLSpecial.AddSubElement(formula2, "A", "2");
                        XMLSpecial.AddSubElement(formula2, "A", "3");
                        XMLSpecial.AddSubElement(formula2, "A", "4");
                        formula2.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula2, "A", "1");
                        XMLSpecial.AddSubElement(formula2, "¬A", "2");
                        XMLSpecial.AddSubElement(formula2, "A", "3");
                        XMLSpecial.AddSubElement(formula2, "A", "4");
                        formula2.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula2, "A", "1");
                        XMLSpecial.AddSubElement(formula2, "A", "2");
                        XMLSpecial.AddSubElement(formula2, "¬A", "3");
                        XMLSpecial.AddSubElement(formula2, "A", "4");
                        formula2.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula2, "A", "1");
                        XMLSpecial.AddSubElement(formula2, "A", "2");
                        XMLSpecial.AddSubElement(formula2, "A", "3");
                        XMLSpecial.AddSubElement(formula2, "¬A", "4");

                        formula3.AppendChild(new XMLMath.Text("C = 1 - "));
                        XMLSpecial.AddSubElement(formula1, "¬A", "1");
                        XMLSpecial.AddSubElement(formula1, "¬A", "2");
                        XMLSpecial.AddSubElement(formula1, "¬A", "3");
                        XMLSpecial.AddSubElement(formula1, "¬A", "4");
                        break;
                    case 3:
                        formula1.AppendChild(new XMLMath.Text("A = "));
                        XMLSpecial.AddSubElement(formula1, "¬A", "1");
                        XMLSpecial.AddSubElement(formula1, "¬A", "2");
                        XMLSpecial.AddSubElement(formula1, "¬A", "3");

                        formula2.AppendChild(new XMLMath.Text("B = "));
                        XMLSpecial.AddSubElement(formula2, "¬A", "1");
                        XMLSpecial.AddSubElement(formula2, "A", "2");
                        XMLSpecial.AddSubElement(formula2, "A", "3");
                        formula2.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula2, "A", "1");
                        XMLSpecial.AddSubElement(formula2, "¬A", "2");
                        XMLSpecial.AddSubElement(formula2, "A", "3");
                        formula2.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula2, "A", "1");
                        XMLSpecial.AddSubElement(formula2, "A", "2");
                        XMLSpecial.AddSubElement(formula2, "¬A", "3");

                        formula3.AppendChild(new XMLMath.Text("C = 1 - "));
                        XMLSpecial.AddSubElement(formula1, "¬A", "1");
                        XMLSpecial.AddSubElement(formula1, "¬A", "2");
                        XMLSpecial.AddSubElement(formula1, "¬A", "3");
                        break;
                    case 2:
                        formula1.AppendChild(new XMLMath.Text("A = "));
                        XMLSpecial.AddSubElement(formula1, "¬A", "1");
                        XMLSpecial.AddSubElement(formula1, "¬A", "2");

                        formula2.AppendChild(new XMLMath.Text("B = "));
                        XMLSpecial.AddSubElement(formula2, "¬A", "1");
                        XMLSpecial.AddSubElement(formula2, "A", "2");
                        formula2.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula2, "A", "1");
                        XMLSpecial.AddSubElement(formula2, "¬A", "2");

                        formula3.AppendChild(new XMLMath.Text("C = 1 - "));
                        XMLSpecial.AddSubElement(formula1, "¬A", "1");
                        XMLSpecial.AddSubElement(formula1, "¬A", "2");
                        break;
                }
                run.AppendChild(t1);
                run.AppendChild(formula1);
                run.AppendChild(formula2);
                run.AppendChild(formula3);
            }
            else
            {
                Text t1 = new Text($"{number}. ");

                run.AppendChild(t1);
            }
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
