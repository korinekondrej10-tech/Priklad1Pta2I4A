using System;
using System.Collections.Generic;
using System.Text;

namespace Priklad1.Třídy
{
    public class Motocykl: Vozidlo
    {
        public Motocykl(int hodiny) : base("Motocykl", hodiny)
        {

        }

        public override decimal VypocetTrzby()
        {
            return Hodiny * 15;
        }
    }
}
