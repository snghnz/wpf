using System;
using System.Collections.Generic;
using System.Text;

namespace Bufe
{
    internal class KosarTermek
    {
        public Termek Termek { get; set; }
        public int Darab { get; set; }

        public override string ToString()
        {
            return $"{Darab} x {Termek.Nev} = {Darab*Termek.Ar} Ft";
        }
    }
}
