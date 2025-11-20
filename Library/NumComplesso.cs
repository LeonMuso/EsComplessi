using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class Complex : IFormattable
    {
        public double R { get; set; }
        public double I { get; set; }
        public double Modulo { get; set; }
        public int Angolo { get; set; }

        public Complex() { }
        public Complex(double r, double i)
        {
            R = r;
            I = i;
        }
        public Complex(double modulo, int angolo)
        {
            R = modulo * Math.Cos(angolo / 180 * Math.PI);
            I = modulo * Math.Sin(angolo / 180 * Math.PI);
        }

        public static Complex Parse(string s)
        {
            s = s.Replace(" ", "").ToLower();

            double r = 0, i = 0;

            // Numero con una parte immaginaria
            if (s.EndsWith("i"))
            {
                string imagPart = s.Substring(0, s.Length - 1);
                if (imagPart == "" || imagPart == "+")
                    i = 1;
                else if (imagPart == "-")
                    i = -1;
                else
                {
                    int plus = imagPart.LastIndexOf('+');
                    int minus = imagPart.LastIndexOf('-');
                    int split = Math.Max(plus, minus);

                    if (split > 0)
                    {
                        string realStr = imagPart.Substring(0, split);
                        string imagStr = imagPart.Substring(split);
                        double.TryParse(realStr, out r);
                        double.TryParse(imagStr, out i);
                    }
                    else
                    {
                        double.TryParse(imagPart, out i);
                    }
                }
            }
            else if (s.Contains("<")) // Forma polare
            {
                var parts = s.Split('<');
                if (parts.Length == 2)
                {
                    double.TryParse(parts[0], out double modulo);
                    double.TryParse(parts[1], out double angolo);
                    r = modulo * Math.Cos(angolo / 180 * Math.PI);
                    i = modulo * Math.Sin(angolo / 180 * Math.PI);
                }
            }
            else // Numero con solo parte reale
            {
                double.TryParse(s, out r);
            }

            return new Complex(r, i);


        }

        public static Complex operator +(Complex Complesso, Complex AltroComplesso)
        {

            return new Complex(Complesso.R + AltroComplesso.R, Complesso.I + AltroComplesso.I);

        }
        public static Complex operator +(Complex Complesso, double AltroComplesso)
        {
            return new Complex(Complesso.R + AltroComplesso, Complesso.I);
        }
        public static Complex operator +(double Complesso, Complex AltroComplesso)
        {
            return new Complex(AltroComplesso.R + Complesso, AltroComplesso.I);
        }





        public static Complex operator -(Complex Complesso, Complex ALtroComplesso)
        {

            return new Complex(Complesso.R - ALtroComplesso.R, Complesso.I - ALtroComplesso.I);

        }

        public static Complex operator -(Complex Complesso, double AltroComplesso)
        {
            return new Complex(Complesso.R - AltroComplesso, Complesso.I);
        }

        public static Complex operator -(double Complesso, Complex AltroComplesso)
        {
            return new Complex(AltroComplesso.R + Complesso, AltroComplesso.I);
        }



        public static Complex operator *(Complex Complesso, Complex AltroComplesso)
        {


            return new Complex((Complesso.R * AltroComplesso.R) - (Complesso.I * AltroComplesso.I),
                (Complesso.R * AltroComplesso.I) + (Complesso.I * AltroComplesso.R));
        }


        public static Complex operator *(Complex Complesso, double AltroComplesso)
        {
            return new Complex(Complesso.R * AltroComplesso, Complesso.I * AltroComplesso);
        }

        public static Complex operator *(double Complesso, Complex AltroComplesso)
        {
            return new Complex(AltroComplesso.R * Complesso, AltroComplesso.I * Complesso);
        }




        public static Complex operator /(Complex Complesso, Complex AltroComplesso)
        {

            return new Complex((Complesso.R * AltroComplesso.R) + (Complesso.I * AltroComplesso.I) /
                               ((AltroComplesso.R * AltroComplesso.R) + (AltroComplesso.I * AltroComplesso.I)),
                               (Complesso.I * AltroComplesso.R) - (Complesso.R * AltroComplesso.I) /
                               ((AltroComplesso.R * AltroComplesso.R) + (AltroComplesso.I * AltroComplesso.I)));
        }

        public static Complex operator /(Complex Complesso, double AltroComplesso)
        {
            if (AltroComplesso == 0)
                throw new DivideByZeroException("Impossibile dividere per zero.");

            return new Complex(Complesso.R / AltroComplesso, Complesso.I / AltroComplesso);
        }
        public static Complex operator /(double Complesso, Complex AltroComplesso)
        {
            if (Complesso == 0)
                throw new DivideByZeroException("Impossibile dividere per zero.");

            return new Complex(AltroComplesso.R / Complesso, AltroComplesso.I / Complesso);
        }
        public override string ToString()
        {
            return $"{R:0} + {I:0}i";
        }
        public string ToString(string format, IFormatProvider formato)
        {
            switch (format)
            {
                case "p":
                    double modulo = Math.Sqrt(R * R + I * I);
                    double angolo = Math.Atan2(I, R) * 180 / Math.PI;
                    return $"{modulo:00} < {angolo:00}";
                case "":
                case "c":
                default:
                    return $"{R:00} + {I:00}i";
            }
        }
    }
}
