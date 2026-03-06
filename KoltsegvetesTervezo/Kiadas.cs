using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoltsegvetesTervezo
{
    internal class Kiadas
    {
        public Kiadas(string kategoria, string leiras, int osszeg, DateTime datum)
        {
            Kategoria = kategoria;
            Leiras = leiras;
            Osszeg = osszeg;
            Datum = datum;
        }

        public string Kategoria { get; set; }
        public string Leiras { get; set; }
        public int Osszeg { get; set; }
        public DateTime Datum { get; set; }
    }
}
