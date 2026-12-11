using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Security.RightsManagement;
using System.Text;
using System.Web;

namespace WPF_1.Semester_Eksamsprojekt
{
    public class Restaurant
    {
        public List<Bestilling> ListeBestilling = new List<Bestilling>();
        public List<Bord> ListeBord = new List<Bord>();
        public List<Medarbejder> ListeMedarbejder = new List<Medarbejder>();
        
        
        public bool TjekBordLedighed(string bordNr)
        {
            int i = 0;
            bool svar = false;
            Bord bord;


            while (i<ListeBord.Count)
            {
                bord = ListeBord[i];
                int INTbordNr = Int32.Parse(bordNr);
                //bord.bordNr = INTbordNr;

                if(bord.bordNr == INTbordNr && bord.ledig == true)
                {
                    svar = true;
                    return svar;
                }
                
                i++;
            }
            return svar;

        }

        public Bord FindBord(string bordNr)
        {
            int i = 0;
            Bord svar = null;

            while(i<ListeBord.Count)
            {
                Bord bord = ListeBord[i];
                int INTbordNr = Int32.Parse(bordNr);

                if (bord.bordNr == INTbordNr)
                {
                    svar = bord;
                }
                i++;
            }
            return svar;
        }

        public bool ReserverBord(string bordNr)
        {
            Bord bordet = null;
            int i = 0;
            bool svar = true;

            while(i<ListeBord.Count)
            {
                Bord bord = ListeBord[i];
                int INTbordNr = Int32.Parse(bordNr);
                if (bord.bordNr == INTbordNr)
                {
                    bord.ledig = false;
                    svar = false;
                }
                i++;
            }
            return svar;
        }

        public Bestilling OpretBestilling(string AntalVoksne, string AntalBørn, string bordNr)
        {
            Bestilling bestilling1 = new Bestilling();
            Bord bord = new Bord();
            int bestillingsNr = BestillingsNr();
            int antalVoksne = Int32.Parse(AntalVoksne);
            int antalBørn = Int32.Parse(AntalBørn);
            int BordNr = Int32.Parse(bordNr);
            bestilling1.antalVoksne = antalVoksne;
            bestilling1.antalBørn = antalBørn;
            bord.bordNr = BordNr;
            //bestilling1.bord.bordNr = BordNr;
            bestilling1.bestillingsNr = bestillingsNr;
            //tilføj til liste
            ListeBestilling.Add(bestilling1);
            return bestilling1;
        }

        private int BestillingsNr()
        {
            Random random = new Random();
            int svar = random.Next(1,2000);
            return svar;
        }

        public bool StartBestilling(string AntalVoksne, string AntalBørn, string bordNr)
        {
            bool svarsvar = true;
            bool svar = TjekBordLedighed(bordNr);
            if(svar == true)
            {
                Bord bord = FindBord(bordNr);
                bool svarRes = ReserverBord(bordNr);
                Bestilling bestilling = OpretBestilling(AntalVoksne, AntalBørn, bordNr);
                return svarsvar;
            }
            else
            {
                return false;
            }
            
        }

        public bool TjekLogInd(string brugernavn, string adgangskode)
        {
            string Brugernavn = brugernavn;
            string Adgangskode = adgangskode;
            bool svar = false;
            Medarbejder medarbejder;
            int i = 0;

            while(i < ListeMedarbejder.Count)
            {
                medarbejder = ListeMedarbejder[i];
                if(medarbejder.brugernavn == Brugernavn && medarbejder.adgangskode == Adgangskode)
                {
                    svar = true;
                    return svar;
                }

                i++;
            }
            return svar;
        }

        public int TjekType(string brugernavn, string adgangskode)
        {
            Medarbejder medarbejder;
            string Brugernavn = brugernavn;
            string Adgangskode = adgangskode;
            int svar = 0;
            int i = 0;
            while(i<ListeMedarbejder.Count)
            {
                medarbejder = ListeMedarbejder[i];
                if (medarbejder.brugernavn == Brugernavn && medarbejder.adgangskode == Adgangskode)
                {
                    svar = medarbejder.type;
                    return svar;
                }
                
                i++;
            }
            return svar;
        }

        public int LogInd(string brugernavn, string adgangskode)
        {
            //Medarbejder medarbejder = new Medarbejder();
            int svar = 0;
            string Brugernavn = brugernavn;
            string Adgangskode = adgangskode;
            bool ErLoggetInd = TjekLogInd(Brugernavn, Adgangskode);

            if(ErLoggetInd == true)
            {
                int tjektype = TjekType(Brugernavn, Adgangskode);
                svar = tjektype;
                return svar;
            }
            else
            {
                return svar;
            }
        }

        public Bord HentBord(string KnapNr)
        {
            Bord bord;
            
            return bord;


        }
        public string FindBordNR(string KnapBordNr)
        {
            int i = 0;
            string svar = "";
            int knapBordNr = Int32.Parse(KnapBordNr);

            Bord bord;

            while (i<ListeBord.Count)
            {
                bord = ListeBord[i];
                if(bord.bordNr == knapBordNr)
                {
                    string knapbordNr;
                    knapbordNr = Convert.ToString(knapBordNr);
                    svar = knapbordNr;
                    return svar;
                }
                i++;
            }
            
            return svar;
        }
    }
}
