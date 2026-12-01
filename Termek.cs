using System;
using System.Collections.Generic;
using System.Text;

namespace Bufe
{
    public class Termek
    {
        public string Nev { get; set; }
        public string Kategoria { get; set; }
        public int Ar { get; set; }
        public int Keszlet { get; set; }

        public Termek(string sor)
        {
            string[] adatok = sor.Split(';');
            Nev = adatok[0];
            Kategoria = adatok[1];
            Ar = int.Parse(adatok[2]);
            Keszlet = int.Parse(adatok[3]);
        }

        public override string ToString()
        {
            return $"{Nev} | Ár: {Ar} Ft | Készlet: {Keszlet}";
        }
    }
}
