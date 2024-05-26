using DocumentFormat.OpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using XMLMath = DocumentFormat.OpenXml.Math;

namespace TV_Artemev_Shadrina_24gr
{
    internal static class XMLSpecial
    {
        public static void AddSubSupElement(XMLMath.OfficeMath formula, string elem, string sub, string sup)
        {
            XMLMath.SubSuperscript script = new XMLMath.SubSuperscript()
            {
                Base = new XMLMath.Base(new Text(elem)),
                SubArgument = new XMLMath.SubArgument(new XMLMath.Text(sub)),
                SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text(sup))
            };
            formula.AppendChild(script);
        }
        public static void AddSubElement(XMLMath.OfficeMath formula, string elem, string sub)
        {
            XMLMath.Subscript script = new XMLMath.Subscript()
            {
                Base = new XMLMath.Base(new XMLMath.Text(elem)),
                SubArgument = new XMLMath.SubArgument(new XMLMath.Text(sub))
            };
            formula.AppendChild(script);
        }
        public static void AddSupElement(XMLMath.OfficeMath formula, string elem, string sup)
        {
            XMLMath.Superscript script = new XMLMath.Superscript()
            {
                Base = new XMLMath.Base(new XMLMath.Text(elem)),
                SuperArgument = new XMLMath.SuperArgument(new XMLMath.Text(sup))
            };
            formula.AppendChild(script);
        }
    }
}
