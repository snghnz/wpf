namespace Lejatszasilista
{
    class Zene
    {
        public string Eloado { get; private set; }
        public string Cim { get; private set; }
        public string Mufaj { get; private set; }
        public string Hossz { get; private set; }

        public int HosszMasodperc
        {
            get
            {
                string[] reszek = Hossz.Split(':');
                return int.Parse(reszek[0]) * 60 + int.Parse(reszek[1]);
            }
        }

        public string Leiras
        {
            get
            {
                return $"{Eloado} – {Cim} ({Hossz})";
            }
        }

        public Zene(string sor)
        {
            string[] adatok = sor.Split(';');
            Eloado = adatok[0];
            Cim = adatok[1];
            Mufaj = adatok[2];
            Hossz = adatok[3];
        }
    }
}
