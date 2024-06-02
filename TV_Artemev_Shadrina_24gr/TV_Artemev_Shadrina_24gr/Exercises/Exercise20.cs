using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;
using Accord.Statistics.Distributions.Univariate;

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
        private string answer;

        public Exercise20(Random rand) : base(rand)
        {

        }
        protected override void v27()
        {
            double m = rand.Next(7, 12) * 500;
            double sigma = 15;
            double p = (double)(rand.Next(90, 100)) / 100;
            text1 = $"Отклонение веса железобетонных изделий от стандарта " +
                $"есть нормальная случайная величина (σ  = 15 кг). В каком диапазоне " +
                $"окажутся с вероятностью {p} веса изделий при их массовом изготовлении, " +
                $"если стандартный вес изделия равен {(double)m / 1000} т?";
            NormalDistribution norm = new NormalDistribution(0, 1);

            double z1 = norm.InverseDistributionFunction((1 - p) / 2);
            double z2 = norm.InverseDistributionFunction((1 + p) / 2);

            double x1 = m + z1 * sigma;
            double x2 = m + z2 * sigma;

            answer = Math.Round(x1, 4) + " < X < " + Math.Round(x2, 4);

        }
        protected override void v28()
        {
            
            text2 = $"{number}. Вероятность выхода из строя опорного подшипника за время эксплуатации t задается формулой: "; 
            text3 = $". Случайная величина Т — время безотказной эксплуатации подшипника (в часах). Найти числовые характеристики случайной величины: M(T), D(T), σ(T).";
            lambda = (double)rand.Next(1, 10) / 100;
            double MT = Math.Round(1.0 / lambda, 4);
            double DT = Math.Round(1.0 / Math.Pow(lambda, 2), 4);
            double sT = MT;
            answer = $"M(T) = {MT}; D(T) = {DT}; σ(T) = {sT}";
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
            Text t = new Text($"{number}. {answer}");
            run.AppendChild(t);
            para.AppendChild(run);
            body.AppendChild(para);
        }
    }
}
