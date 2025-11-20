using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class Rettangolo : IFormattable
    {
        public float Base { get; set; }
        public float Altezza { get; set; }
        public float CalcolaPerimetro()
        {
            float perimetro = (this.Base + this.Altezza)*2;
            return perimetro;
        }
        public float CalcolaArea()
        {
            float area = this.Base * this.Altezza;
            return area;
        }
        public string ToString(string format, IFormatProvider formatProvider)
        {
            return "";
        }
    }
}
