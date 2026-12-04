using System;
using System.Collections.Generic;
using System.Text;

namespace WPF_1.Semester_Eksamsprojekt
{
    public class Restaurant
    {
        public List<Bestilling> ListeBestilling = new List<Bestilling>();
        public List<Bord> ListeBord = new List<Bord>();

        public bool TjekBordLedighed(string bordNr)
        {
            int i = 0;

            Bord bord;

            while (i<ListeBord.Count)
            {
                bord = ListeBord[i];
                int INTbordNr = Int32.Parse(bordNr);
                //bord.bordNr = INTbordNr;

                if(bord.bordNr == INTbordNr && bord.ledig == true)
                { 
                    return true;
                }
                
                i++;
            }
            return false;

        }
    }
}
