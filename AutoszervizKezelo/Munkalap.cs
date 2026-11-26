using System;
using System.Collections.Generic;
using System.Text;

namespace AutoszervizKezelo
{
    public class munkalap
    {
        public string ugyfelNev { get; set; }

        public string Kategoria { get; set; }

        public int Munkaora { get; set; }
        public int Alkatreszar { get; set; }
        public bool garancialis { get; set; }

        public munkalap(string sor)
        {
            string[] adatok = sor.Split(';');
            ugyfelNev = adatok[0];
            Kategoria = adatok[1];
            Munkaora = int.Parse(adatok[2]);
            Alkatreszar = int.Parse(adatok[3]);
            garancialis = bool.Parse(adatok[4]);
        }
        public int FizetendoOsszeg()
        {
            if (garancialis)
            {
                return 0;
            }

            int oradij = Kategoria == "MOTOR" ? 15000 : 12000;

            return Munkaora * oradij + Alkatreszar;
        }
        public override string ToString()
        {
            string statusz = garancialis ? "Garanciális" : "Fizetős";
            return $"Ügyfél: {ugyfelNev}, Kategória: {Kategoria}, " +
                   $"Munkaórák: {Munkaora}, Alkatrészár: {Alkatreszar} Ft, " +
                   $"Státusz: {statusz}, Fizetendő: {FizetendoOsszeg()} Ft";
        }

    }
}
