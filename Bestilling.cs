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

        public List<Retter> ListeBestilteRetter = new List<Retter>();

    }
}
