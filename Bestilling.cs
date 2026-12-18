using System;
using System.Collections.Generic;
using System.Text;

//Mobprogrammering: vi har kodet alt sammen.
//Navnene i kommentarerne repræsentere personen, der har skrivet koden.

namespace WPF_1.Semester_Eksamsprojekt //Maren
{
    public class Bestilling
    {
        public Bord bord;
        public int bestillingsNr;
        public int antalVoksne;
        public int antalBørn;
        public double totalBeløb;
        public bool erBetalt = false;

        public override string ToString()
        {
            return "Bestilling: " + bestillingsNr;
        }
        public List<Retter> ListeBestilteRetter = new List<Retter>();

        public DateTime startTid = DateTime.Now; 

        public string TidTilbage()
        {
            TimeSpan resterende = startTid.AddHours(2) - DateTime.Now;
            if(resterende.TotalMinutes <= 0)
            {
                return "Tiden er gået";
            }

            return resterende.Hours + " t " + resterende.Minutes + " min"; 
        }

    }
}
