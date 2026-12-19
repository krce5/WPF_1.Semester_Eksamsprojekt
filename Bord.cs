using System;
using System.Collections.Generic;
using System.Text;
//Mobprogrammering: vi har kodet alt sammen.
//Navnene i kommentarerne repræsentere personen, der har skrivet koden.

namespace WPF_1.Semester_Eksamsprojekt
{
    public class Bord //Maren
    {
        public Bestilling bestilling;
        public int bordNr;
        public bool ledig;
        public bool skalRengøres;
        public override string ToString()
        {
                return "Bord " + bordNr + " - bordet er tom: " + ledig;
        }
    }
}
