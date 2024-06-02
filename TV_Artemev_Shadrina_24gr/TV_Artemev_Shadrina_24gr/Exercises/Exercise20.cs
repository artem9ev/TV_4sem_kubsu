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
    internal class Exercise20 : Exercise
    {
        private string text1;
        private string text2;
        private string text3;
        private int number;

        private double lambda;
        private double sigma;
        private double p;
        private double m;
        private bool isV27 = false;

        public Exercise20(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            sigma = 15;
            p = 0.97d;
            m = 4.5d;
            text1 = $"{number}. Отклонение веса железобетонных изделий от стандарта есть нормальная случайная величина (σ = {sigma} кг). " +
                $"В каком диапазоне окажутся с вероятностью {p} веса изделий при их массовом изготовлении, если стандартный вес изделия равен {m} т?";
            
        }
        protected override void v28()
        {
            lambda = 0.01d;
            text2 = $"{number}. Вероятность выхода из строя опорного подшипника за время эксплуатации t задается формулой: "; // тут формула
            text3 = $". Случайная величина Т — время безотказной эксплуатации подшипника (в часах). Найти числовые характеристики случайной величины: M(T), D(T), σ(T).";
        }

        public override void Generate(int number)
        {
            this.number = number;
            if (rand.Next(0, 2) == 1)
            {
                isV27 = true;
                v27();
            }
            else
            {
                isV27 = false;
                v28();
            }
        }
        public override void WriteQuestion(Body body)
        {
            Paragraph para = new Paragraph();
            Run run = new Run();
            if (isV27)
            {
                run.AppendChild(new Text(text1));
                para.AppendChild(run);
                body.AppendChild(para);
            }
            else
            {
                XMLMath.OfficeMath formula = new XMLMath.OfficeMath();
                XMLMath.Run mrun = new XMLMath.Run(formula);
                XMLMath.Paragraph mpara = new XMLMath.Paragraph(mrun);

                formula.AppendChild(new XMLMath.Text("P(t) = 1-"));
                formula.AppendChild(new XMLMath.Superscript()
                {
                    Base = new XMLMath.Base(new XMLMath.Text("e")),
                    SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text($"-{lambda}t"))
                });

                run.AppendChild(mpara);
                para.AppendChild(new Run(new Text(text2)));
                para.AppendChild(run);
                para.AppendChild(new Run(new Text(text3)));
                body.AppendChild(para);
            }
            
        }
        public override void WriteAnswer(Body body)
        {
            Paragraph para = new Paragraph();
            Run run = new Run();
            //Text t = new Text($"{number}. a) {answer1};    б) {answer2};");
            //run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
