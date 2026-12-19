using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Security.RightsManagement;
using System.Text;
using System.Web;
using System.Windows;
using System.Windows.Controls;

//Mobprogrammering: vi har kodet alt sammen.
//Navnene i kommentarerne repræsentere personen, der har skrivet koden.
namespace WPF_1.Semester_Eksamsprojekt
{
    
    public class Restaurant //Bastian Tobias
    {
        public List<Bestilling> ListeBestilling = new List<Bestilling>();
        public List<Bord> ListeBord = new List<Bord>();
        public List<Medarbejder> ListeMedarbejder = new List<Medarbejder>();

        public List<Retter> ListeRetter = new List<Retter>();
        
        Retter r1 = new Retter ( "Coca cola zero", 1, 40, "Lækkert sukkerfri læskedrink", false);
        Retter r2 = new Retter("Hosomaki", 5, 0, "Hosomaki sushi uden fisk", false);
        Retter r3 = new Retter("Pølser med pomfritter", 6, 0, "2 små pølser og pomfritter i børnestørrelse", false);
        Retter r4 = new Retter("Pho Bo Suppe", 2, 0, "Vietnamesisk nudel suppe med langtidskogt fond, oksekød og oksekødskugler. Serveres med frisk grønt og urter.", false);
        Retter r5 = new Retter("Uramaki Savory Bite", 3, 0, "Crispy chicken med agurk, purløg, chilli mayo, teriyaki & kimchi-sesam", false);
        Retter r6 = new Retter("Nudler med tofu og rejer", 4, 0, "Friske grønt, teriyaki sovs og edamame bønner.", false);
        Bord b1 = new Bord { bordNr = 1 , ledig = true};
        Bord b2 = new Bord { bordNr = 2, ledig = true };
        Bord b3 = new Bord { bordNr = 3, ledig = true };
        Bord b4 = new Bord { bordNr = 4, ledig = true };
        Bord b5 = new Bord { bordNr = 5, ledig = true };
        Bord b6 = new Bord { bordNr = 6, ledig = true };
        Bord b7 = new Bord { bordNr = 7, ledig = true };
        Bord b8 = new Bord { bordNr = 8, ledig = true };
        Bord b9 = new Bord { bordNr = 9, ledig = true };
        Bord b10 = new Bord { bordNr = 10, ledig = true };
        Bord b11 = new Bord { bordNr = 11, ledig = true };
        Bord b12 = new Bord { bordNr = 12, ledig = true };
        Bord b13 = new Bord { bordNr = 13, ledig = true };
        Bord b14 = new Bord { bordNr = 14, ledig = true };
        Bord b15 = new Bord { bordNr = 15, ledig = true };
        Medarbejder m1 = new Medarbejder { brugernavn = "Carlos", adgangskode = "123", type = 1 };
        Medarbejder m2 = new Medarbejder { brugernavn = "Svend", adgangskode = "456", type = 2 };
        Medarbejder m3 = new Medarbejder { brugernavn = "Hanne", adgangskode = "789", type = 3 };
        public Restaurant()
        {
            ListeMedarbejder.Add(m1);
            ListeMedarbejder.Add(m2);
            ListeMedarbejder.Add(m3);
            ListeRetter.Add(r1);
            ListeRetter.Add(r2);
            ListeRetter.Add(r3);
            ListeRetter.Add(r4);
            ListeRetter.Add(r5);
            ListeRetter.Add(r6);
            ListeBord.Add(b1);
            ListeBord.Add(b2);
            ListeBord.Add(b3);
            ListeBord.Add(b4);
            ListeBord.Add(b5);
            ListeBord.Add(b6);
            ListeBord.Add(b7);
            ListeBord.Add(b8);
            ListeBord.Add(b9);
            ListeBord.Add(b10);
            ListeBord.Add(b11);
            ListeBord.Add(b12);
            ListeBord.Add(b13);
            ListeBord.Add(b14);
            ListeBord.Add(b15);
        }
        
        public bool TjekBordLedighed(string bordNr) //Bastian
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

        public Bord FindBord(string bordNr) //Tobias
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

        public bool ReserverBord(string bordNr) //Bastian 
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

        public Bestilling OpretBestilling(string AntalVoksne, string AntalBørn, string bordNr) //Bastian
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

            bestilling1.bestillingsNr = bestillingsNr;

            //vi kobler bestillingen sammen med bordet og tilbage til bestillingen
            bestilling1.bord = FindBord(bordNr); 
            bestilling1.bord.bestilling = bestilling1; // 
           
            ListeBestilling.Add(bestilling1);
                 //MessageBox.Show(
                 //  "Antal bestillinger: " +
                 //  ListeBestilling.Count);
            return bestilling1;
        }

        public void GemBestillingerSomTxt2 () //Kristine
        {
            string filsti = Path.Combine(AppContext.BaseDirectory, "gemteBestilling2.txt"); //Fortæller hvor filen skal gemmes

            string tekst = "";
            int i = 0;
            while(i< ListeBestilling.Count)
            {
                Bestilling bestilling = ListeBestilling[i];

                tekst = tekst +
                    "Bord nummer: " + bestilling.bord.bordNr + Environment.NewLine +
                    "Bestillings nummer: " + bestilling.bestillingsNr + Environment.NewLine +
                    "Antal voksne: " + bestilling.antalVoksne + Environment.NewLine +
                    "Antal børn: " + bestilling.antalBørn + Environment.NewLine +
                    "Bestilte retter:" + Environment.NewLine;

                int j = 0;
                while(j < bestilling.ListeBestilteRetter.Count)
                {
                    tekst = tekst +
                        bestilling.ListeBestilteRetter[j].navn + Environment.NewLine;

                    j++;
                }

                tekst = tekst +
                    "-----------------------------" + Environment.NewLine;
                i++;
            }
            File.WriteAllText(filsti, tekst, Encoding.UTF8);

        }

        private int BestillingsNr() //Bastian
        {
            Random random = new Random();
            int svar = random.Next(1,2000);
            return svar;
        }

        public Bestilling StartBestilling(string AntalVoksne, string AntalBørn, string bordNr) //Bastian
        {
            Bestilling bestilling;
            bool svarsvar = true;
            bool svar = TjekBordLedighed(bordNr);
            if(svar == true)
            {
                Bord bord = FindBord(bordNr);
                bool svarRes = ReserverBord(bordNr);
                bestilling = OpretBestilling(AntalVoksne, AntalBørn, bordNr);
                return bestilling;
            }
            else
            {
                return null;
            }
            
        }

        public bool TjekLogInd(string brugernavn, string adgangskode) //Bastian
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

        public int TjekType(string brugernavn, string adgangskode) //Maren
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

        public int LogInd(string brugernavn, string adgangskode) //Maren
        {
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

        public string FindBordNR(string KnapBordNr) //Tobias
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

        public int FindRetternesID(int knapID) //Kristine
        {
            int svar = 0;
            int i = 0;

            while(i < ListeRetter.Count)
            {
                Retter retter = ListeRetter[i];
                if(retter.kategoriID == knapID)
                {
                    svar = knapID;
                    return svar;
                }
                i++;
            }
            return svar;
        }

        public List<Retter> Filter(int knapID) //Kristine
        {
            List<Retter> ListeFilterMenu = new List<Retter>();
            int KnapID = FindRetternesID(knapID);
            int i = 0;
            while(i < ListeRetter.Count)
            {
                if(KnapID == ListeRetter[i].kategoriID)
                {
                    ListeFilterMenu.Add(ListeRetter[i]);
                }
                i++;
            }
            return ListeFilterMenu;
        }

        public Bestilling HentBestilling(int bestillingsNr) //Kristine
        {
            Bestilling bestilling;
            int i = 0;
            while(i < ListeBestilling.Count)
            {
                bestilling = ListeBestilling[i];

                if(bestilling.bestillingsNr == bestillingsNr)
                {
                    bestilling = ListeBestilling[i];
                    return bestilling;
                }
                i++;
            }

            return null;
        }

        public bool OpdaterBestilling(int bestillingsNr, List<Retter> aktuelleRetter) //Kristine
        {
            bool svar = false;
            Bestilling bestilling = HentBestilling(bestillingsNr);
            if (bestilling != null)
            {
                int i = 0;
                while (i < aktuelleRetter.Count)
                {
                    //Vi opretter et nyt objekt, så ændringer i retten ikke påvirker menuen eller andre bestillinger.
                    Retter ret = aktuelleRetter[i];
                    Retter nyRet = new Retter(
                        ret.navn,
                        ret.kategoriID,
                        ret.pris,
                        ret.indhold,
                        false
                        );

                    bestilling.ListeBestilteRetter.Add(nyRet);
                    i++;
                }
                svar = true;
                return svar;
            }
            else
            {
                svar = false;
                return svar;
            }
        }

        public string UdskrivOrdre(int bestillingsNr) //Kristine
        {
            Bestilling bestilling = HentBestilling(bestillingsNr);

            double TotalBeløb = UdregnPris(bestilling.bestillingsNr);

            string svar = "";
           
            if (bestilling != null)
            {
                Bestilling lokal;
                int i = 0;
                while (i < ListeBestilling.Count)
                {
                    lokal = ListeBestilling[i];
                    if(bestillingsNr == ListeBestilling[i].bestillingsNr)
                    {
                        svar =
                           "Bestillings nummer: " + bestilling.bestillingsNr + Environment.NewLine +
                           "Voksne: " + bestilling.antalVoksne + "; Børn: " + bestilling.antalBørn + "\n" +
                           "Tid tilbage: " + bestilling.TidTilbage() + Environment.NewLine +
                           "Bestilte retter:" + Environment.NewLine;

                        int j = 0;
                        while (j < bestilling.ListeBestilteRetter.Count)
                        {
                            svar = svar +
                                bestilling.ListeBestilteRetter[j].navn + Environment.NewLine;
                            j++;
                        }

                        svar = svar +
                            "Total beløb: " + TotalBeløb;
                    }
                    i++;
                }
            }
            return svar;

        }

        public double UdregnPris(int bestillingsNr) //Bastian
        {
            double TotalPris = 0;
            Bestilling bestilling = HentBestilling(bestillingsNr);
            if (bestilling != null)
            {
                double AYCEPris = UdregnAYCEPris(bestilling.antalVoksne, bestilling.antalBørn);

                double EkstraPris = UdregnEkstraPris(bestilling.ListeBestilteRetter);

                TotalPris = AYCEPris + EkstraPris;

                return TotalPris;
            }
            return TotalPris;
        }

        public double UdregnAYCEPris(int antalVoksne, int antalBørn) //Bastian
        {
            double prisPrVoksen = 249;

            double prisPrBørn = 125;

            double totalPris = (prisPrVoksen * antalVoksne) + (prisPrBørn * antalBørn);

            return totalPris;
        }

        public double UdregnEkstraPris(List<Retter>listeBestilteRetter) //Bastian
        {
            double totalPris = 0;

            Retter ret;

            int i = 0;
            while(i<listeBestilteRetter.Count)
            {
                ret = listeBestilteRetter[i];

                totalPris = totalPris + listeBestilteRetter[i].pris;

                i++;
            }

            return totalPris;

        }
        public bool AcceptereBetaling(int bestillingsNr) //Maren
        {
            bool bestilingbetalt = BestillingBetal(bestillingsNr);
            return bestilingbetalt;
        }
       
        public bool BestillingBetal(int bestillingsNr) //Maren
        {
            Bestilling bestilling = HentBestilling(bestillingsNr);
            if (bestilling != null)
            {
                // Markerer bestillingen som betalt.
                bestilling.erBetalt = true;

                // Fjern kun bestillingen fra bordet - bordet skal fortsat være optaget.
                if (bestilling.bord != null)
                {
                    bestilling.bord.bestilling = null;
                    bestilling.bord.skalRengøres = true;
                    bestilling.bord.ledig = false;
                }

                // Fjern den betalte bestilling, så den ikke kan vises igen.
                ListeBestilling.Remove(bestilling);
                GemBestillingerSomTxt2();
                return true;
            }

            return false;
        }
        public List<Retter> VisIkkeFærdigeRetter(int bordNr) // Tobias
        {
            List<Retter> ListHentRetterKlar = new List<Retter>();
            string BordNr = Convert.ToString(bordNr);
            Bord bord = FindBord(BordNr);
            if(bord == null || bord.bestilling == null)
            {
                return ListHentRetterKlar;
            }
            int bestillingsNr = bord.bestilling.bestillingsNr;
            Bestilling bestilling = HentBestilling(bestillingsNr);
            if(bestilling != null)
            { 
                ListHentRetterKlar = HentBestilteRetter(bestillingsNr);
            }
            return ListHentRetterKlar;
        }
        public List<Retter> HentBestilteRetter(int bestillingsNr) // Tobias
        {
            List<Retter> ListBestillingRetter = new List<Retter>();
            int j = 0;
            Bestilling bestilling = HentBestilling(bestillingsNr);
            if (bestilling != null && bestilling.bestillingsNr == bestillingsNr)
            {
                while(j<bestilling.ListeBestilteRetter.Count)
                 {
                    if (bestilling.ListeBestilteRetter[j].erFærdig == false)
                    {
                      ListBestillingRetter.Add(bestilling.ListeBestilteRetter[j]);
                    }

                  j++;
                 }
                return ListBestillingRetter;
            }
            else
            {
                return null;
            }
        }
        public Retter OpretRet(string Navn, int KategoriID, double Pris, string KategoriIndhold, bool erFærdig) // Tobias
        {
            Retter retter = new Retter(Navn, KategoriID, Pris, KategoriIndhold, erFærdig);


            return retter;
        }
    } 
}
