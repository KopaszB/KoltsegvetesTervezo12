using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoltsegvetesTervezo
{
    internal class Bevetel
    {
        public Bevetel(string forras, int osszeg)
        {
            Forras = forras;
            Osszeg = osszeg;
        }

        public string Forras { get; set; }
        public int Osszeg { get; set; }
    }
}
