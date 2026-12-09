using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication.ExtendedProtection;
namespace LinqDemo
{
    public enum Vzacnost { Bronz, Zelezo, Zlato, Diamant, Wakanda }
    public enum Druh { Helma, Rukavice, Mec, Stit, Brnenie, Lektvar }
    public class Predmet
    {
        public string Nazov { get; set; }
        public Druh Druh { get; set; }
        public Vzacnost Vzacnost { get; set; }
        public int Cena { get; set; }
        public Predmet(string nazov, Druh druh, Vzacnost vzacnost, int cena)
        {
            Nazov = nazov;
            Druh = druh;
            Vzacnost = vzacnost;
            Cena = cena;
        }
        public override string ToString()
        {
            return $"{Nazov} | {Druh} | {Vzacnost} | {Cena} zlata";
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            List<Predmet> predmety = new List<Predmet>
            {
                new Predmet("Bronzová helma",          Druh.Helma,    Vzacnost.Bronz,   40),
                new Predmet("Bronzové rukavice",       Druh.Rukavice, Vzacnost.Bronz,   25),
                new Predmet("Bronzový meč",            Druh.Mec,      Vzacnost.Bronz,   60),
                new Predmet("Bronzový štít",           Druh.Stit,     Vzacnost.Bronz,   50),
                new Predmet("Bronzové brnenie",        Druh.Brnenie,  Vzacnost.Bronz,   70),
                new Predmet("Bronzový elixír",         Druh.Lektvar,  Vzacnost.Bronz,   30),
                new Predmet("Železná helma",           Druh.Helma,    Vzacnost.Zelezo,  100),
                new Predmet("Železné rukavice",        Druh.Rukavice, Vzacnost.Zelezo,  80),
                new Predmet("Železný meč",             Druh.Mec,      Vzacnost.Zelezo,  150),
                new Predmet("Železný štít",            Druh.Stit,     Vzacnost.Zelezo,  120),
                new Predmet("Železné brnenie",         Druh.Brnenie,  Vzacnost.Zelezo,  200),
                new Predmet("Železný elixír",          Druh.Lektvar,  Vzacnost.Zelezo,  90),
                new Predmet("Zlatá helma kráľa",       Druh.Helma,    Vzacnost.Zlato,   2500),
                new Predmet("Zlaté rukavice",          Druh.Rukavice, Vzacnost.Zlato,   2100),
                new Predmet("Zlatý meč",               Druh.Mec,      Vzacnost.Zlato,   2800),
                new Predmet("Zlatý štít",              Druh.Stit,     Vzacnost.Zlato,   2600),
                new Predmet("Zlaté brnenie",           Druh.Brnenie,  Vzacnost.Zlato,   3200),
                new Predmet("Zlatý elixír",            Druh.Lektvar,  Vzacnost.Zlato,   2000),
                new Predmet("Diamantová helma",        Druh.Helma,    Vzacnost.Diamant, 5500),
                new Predmet("Diamantové rukavice",     Druh.Rukavice, Vzacnost.Diamant, 4500),
                new Predmet("Diamantový meč",          Druh.Mec,      Vzacnost.Diamant, 6200),
                new Predmet("Diamantový štít",         Druh.Stit,     Vzacnost.Diamant, 6000),
                new Predmet("Diamantové brnenie",      Druh.Brnenie,  Vzacnost.Diamant, 6500),
                new Predmet("Diamantový elixír",       Druh.Lektvar,  Vzacnost.Diamant, 5200),
                new Predmet("Vibraniová helma",        Druh.Helma,    Vzacnost.Wakanda, 13000),
                new Predmet("Vibraniové rukavice",     Druh.Rukavice, Vzacnost.Wakanda, 10000),
                new Predmet("Vibraniový meč",          Druh.Mec,      Vzacnost.Wakanda, 15000),
                new Predmet("Vibraniový štít",         Druh.Stit,     Vzacnost.Wakanda, 12000),
                new Predmet("Vibraniové brnenie",      Druh.Brnenie,  Vzacnost.Wakanda, 14000),
                new Predmet("Elixír bylín Wakandy",    Druh.Lektvar,  Vzacnost.Wakanda, 9000)
            };
            






           
            


            //foreach (var Item in predmety)
            //{
            //    if (Item.Vzacnost == Vzacnost.Diamant) 
            //    {
            //        DiaPredmety.Add(Item);
            //    }
            //}

            
        

            var SumaCienRukavic = predmety.Where(x => x.Druh == Druh.Rukavice).Sum(x => x.Cena);
            Console.WriteLine(SumaCienRukavic);


        }
    }
}