using System;
using System.Collections.Generic;
using System.Text;

namespace Priklad1.Třídy
{
    public class Elektromobil : Vozidlo
    {
        public Elektromobil(int hodiny) : base("Elektromobil", hodiny)
        {

        }

        public override decimal VypocetTrzby()
        {
            if(Hodiny <= 1)
            {
                return 0;
            }
            return (Hodiny - 1) * 20;
        }
    }
}
