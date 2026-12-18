using System;
using System.Collections.Generic;
using System.Text;
//Mobprogrammering: vi har kodet alt sammen.
//Navnene i kommentarerne repræsentere personen, der har skrivet koden.

namespace WPF_1.Semester_Eksamsprojekt
{
    public class Retter //Kristine
    {
        public int kategoriID;
        public string navn;
        public string indhold;
        public double pris;
        public bool erFærdig = false;

        public Retter(string Navn, int KategoriID, double Pris, string kategoriIndhold, bool erFærdig)
        {
            this.navn = Navn;
            this.kategoriID = KategoriID;
            this.pris = Pris;
            this.indhold = kategoriIndhold;
            this.erFærdig = erFærdig;

        }

        public override string ToString()
        {
            return navn + "; " + pris + " kr" + "\n" +
               indhold + "\n" + 
               "------------------";
        }
    }
}
