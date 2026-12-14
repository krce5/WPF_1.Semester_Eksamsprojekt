using System;
using System.Collections.Generic;
using System.Text;

namespace WPF_1.Semester_Eksamsprojekt
{
    public class Retter
    {
        public int kategoriID;
        public string navn;
        public string indhold;
        public double pris;

        public override string ToString()
        {
            return navn + "; " + pris + " kr" + "\n" +
               indhold + "\n" + 
               "------------------";
        }
    }
}
