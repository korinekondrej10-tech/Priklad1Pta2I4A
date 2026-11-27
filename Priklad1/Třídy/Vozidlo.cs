using System;
using System.Collections.Generic;
using System.Text;

namespace Priklad1.Třídy
{
    public class Vozidlo
    {
        public string Nazev { get; set; }
        public int Hodiny { get; set; }

        public Vozidlo(string nazev, int hodiny)
        {
            Nazev = nazev;
            Hodiny = hodiny;
        }

        public virtual decimal VypocetTrzby()
        {
            return 0;
        }

        public override string ToString()
        {
            return $"{Nazev} - {Hodiny} hodiny - {VypocetTrzby()} Kč";
        }

    }
}
