namespace ServiceManager
{
    public class Zakazka
    {
        public string Zakaznik { get; set; }
        public string Zariadenie { get; set; }
        public string Porucha { get; set; }
        public double Cena { get; set; }
        public string Telefon { get; set; }
        public bool Hotovo { get; set; }

        public Zakazka(string zakaznik, string zariadenie,
                       string porucha, double cena, string telefon)
        {
            Zakaznik = zakaznik;
            Zariadenie = zariadenie;
            Porucha = porucha;
            Cena = cena;
            Telefon = telefon;
            Hotovo = false;
        }
    }
}