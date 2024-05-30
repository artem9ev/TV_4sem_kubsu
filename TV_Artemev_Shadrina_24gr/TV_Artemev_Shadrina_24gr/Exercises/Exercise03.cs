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

        private int n1;
        private int v28answer;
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
            isV27 = false;
            bool third, second, first = rand.Next(0, 2) == 0; // true => решка
            if (first) // если первая монета - решка
            {
                third = true;
                second = rand.Next(0, 2) == 0; // true => решка
                v28answer = second ? 4 : 3;
            }
            else
            {
                second = false;
                third = rand.Next(0, 2) == 0; // true => решка
                v28answer = third ? 2 : 1;
            }
            text1 = $"{number}. Опыт состоит в бросании двух монет. Рассматриваются следующие события: A — появление " +
                $"{(first ? "решки" : "герба")} на первой монете; D — появление {(second ? "решки" : "герба")} на второй монете; " +
                $"E — появление двух {(third ? "решек" : "гербов")}. Определите, каким событиям данного списка " +
                $"равносильны следующие события: а) D∩E; б) A∪ E.";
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
            
            if (isV27)
            {
                Text t1 = new Text(text1);
                Text t2 = new Text(text2);
                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
                XMLMath.Run mrun = new XMLMath.Run(formula);
                XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);
                XMLSpecial.AddSubElement(formula, " A", "i");
                Run run1 = new Run(t1);
                Run run2 = new Run(mpara);
                Run run3 = new Run(t2);
                Paragraph para = new Paragraph(run1, run2, run3);

                body.AppendChild(para);
            }
            else
            {
                Text t1 = new Text(text1);

                Run run1 = new Run(t1);
                Paragraph para = new Paragraph(run1);

                body.AppendChild(para);
            }
        }
        public override void WriteAnswer(Body body)
        {            
            if (isV27)
            {
                Text t1 = new Text($"{number}. ");
                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
                XMLMath.Run mrun = new XMLMath.Run(formula);
                XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);
                Run run = new Run(mpara);
                
                switch (n1)
                { 
                    case 4:
                        formula.AppendChild(new XMLMath.Text("A = "));
                        XMLSpecial.AddSubElement(formula, "¬A", "1");
                        XMLSpecial.AddSubElement(formula, "¬A", "2");
                        XMLSpecial.AddSubElement(formula, "¬A", "3");
                        XMLSpecial.AddSubElement(formula, "¬A", "4");

                        formula.AppendChild(new CarriageReturn());
                        formula.AppendChild(new XMLMath.Text("B = "));
                        XMLSpecial.AddSubElement(formula, "¬A", "1");
                        XMLSpecial.AddSubElement(formula, "A", "2");
                        XMLSpecial.AddSubElement(formula, "A", "3");
                        XMLSpecial.AddSubElement(formula, "A", "4");
                        formula.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula, "A", "1");
                        XMLSpecial.AddSubElement(formula, "¬A", "2");
                        XMLSpecial.AddSubElement(formula, "A", "3");
                        XMLSpecial.AddSubElement(formula, "A", "4");
                        formula.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula, "A", "1");
                        XMLSpecial.AddSubElement(formula, "A", "2");
                        XMLSpecial.AddSubElement(formula, "¬A", "3");
                        XMLSpecial.AddSubElement(formula, "A", "4");
                        formula.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula, "A", "1");
                        XMLSpecial.AddSubElement(formula, "A", "2");
                        XMLSpecial.AddSubElement(formula, "A", "3");
                        XMLSpecial.AddSubElement(formula, "¬A", "4");

                        formula.AppendChild(new CarriageReturn());
                        formula.AppendChild(new XMLMath.Text("C = 1 - "));
                        XMLSpecial.AddSubElement(formula, "¬A", "1");
                        XMLSpecial.AddSubElement(formula, "¬A", "2");
                        XMLSpecial.AddSubElement(formula, "¬A", "3");
                        XMLSpecial.AddSubElement(formula, "¬A", "4");
                        break;
                    case 3:
                        formula.AppendChild(new XMLMath.Text("A = "));
                        XMLSpecial.AddSubElement(formula, "¬A", "1");
                        XMLSpecial.AddSubElement(formula, "¬A", "2");
                        XMLSpecial.AddSubElement(formula, "¬A", "3");

                        formula.AppendChild(new CarriageReturn());

                        formula.AppendChild(new XMLMath.Text("B = "));
                        XMLSpecial.AddSubElement(formula, "¬A", "1");
                        XMLSpecial.AddSubElement(formula, "A", "2");
                        XMLSpecial.AddSubElement(formula, "A", "3");
                        formula.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula, "A", "1");
                        XMLSpecial.AddSubElement(formula, "¬A", "2");
                        XMLSpecial.AddSubElement(formula, "A", "3");
                        formula.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula, "A", "1");
                        XMLSpecial.AddSubElement(formula, "A", "2");
                        XMLSpecial.AddSubElement(formula, "¬A", "3");

                        formula.AppendChild(new CarriageReturn());

                        formula.AppendChild(new XMLMath.Text("C = 1 - "));
                        XMLSpecial.AddSubElement(formula, "¬A", "1");
                        XMLSpecial.AddSubElement(formula, "¬A", "2");
                        XMLSpecial.AddSubElement(formula, "¬A", "3");
                        break;
                    case 2:
                        formula.AppendChild(new XMLMath.Text("A = "));
                        XMLSpecial.AddSubElement(formula, "¬A", "1");
                        XMLSpecial.AddSubElement(formula, "¬A", "2");

                        formula.AppendChild(new CarriageReturn());

                        formula.AppendChild(new XMLMath.Text("B = "));
                        XMLSpecial.AddSubElement(formula, "¬A", "1");
                        XMLSpecial.AddSubElement(formula, "A", "2");
                        formula.AppendChild(new XMLMath.Text("+"));
                        XMLSpecial.AddSubElement(formula, "A", "1");
                        XMLSpecial.AddSubElement(formula, "¬A", "2");

                        formula.AppendChild(new CarriageReturn());

                        formula.AppendChild(new XMLMath.Text("C = 1 - "));
                        XMLSpecial.AddSubElement(formula, "¬A", "1");
                        XMLSpecial.AddSubElement(formula, "¬A", "2");
                        break;
                }
                body.AppendChild(new Paragraph(new Run(t1), run));
            }
            else // v28
            {
                Text t1 = new Text($"{number}. ");
                Text t2 = new Text();
                switch (v28answer)
                {
                    case 1:
                        t2.Text = "а) E; б) A";
                        break;
                    case 3:
                        t2.Text = "а) ⊘  ; б) A";
                        break;
                    case 2:
                        t2.Text = "а) ⊘  ; б) A";
                        break;
                    case 4:
                        t2.Text = "а) E; б) A";
                        break;
                }
                body.AppendChild(new Paragraph(new Run(t1, t2)));
            }
        }
    }
}
