namespace ServiceManager
{
    public class Zakazka
    {
        public string Zakaznik { get; set; }
        public string Zariadenie { get; set; }
        public string Porucha { get; set; }
        public double Cena { get; set; }

        public Zakazka(string zakaznik, string zariadenie, string porucha, double cena)
        {
            Zakaznik = zakaznik;
            Zariadenie = zariadenie;
            Porucha = porucha;
            Cena = cena;
        }
    }
}
