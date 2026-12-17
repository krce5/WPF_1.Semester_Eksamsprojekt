using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

//Mobprogrammering: vi har kodet alt sammen.
//Navnene i kommentarerne repræsentere personen, der har skrivet koden.
namespace WPF_1.Semester_Eksamsprojekt
{
    /// <summary>
    /// Interaction logic for Kasseside.xaml
    /// </summary>
    public partial class Kasseside : Window
    {
        private Restaurant restaurant;
       public List<Bestilling> ListTest = new List<Bestilling>();
        public Kasseside(Restaurant restaurant) //Tobias
        {
            InitializeComponent();
            this.restaurant = restaurant;
        }

        private void KnapBord1_Click(object sender, RoutedEventArgs e) //Maren
        {
            string knapNr = "1";
            VisBestilling(knapNr);
            HentBestillingTilBetal(knapNr);
            
        }
   

        private void KnapBord2_Click(object sender, RoutedEventArgs e)
        {
            string knapNr = "2";
            VisBestilling(knapNr);
            HentBestillingTilBetal(knapNr);
        }

        private void KnapBord3_Click(object sender, RoutedEventArgs e) //Maren
        {
            string knapNr = "3";
            VisBestilling(knapNr);
            HentBestillingTilBetal(knapNr);
        }

        private void KnapBord4_Click(object sender, RoutedEventArgs e)
        {
            string knapNr = "4";
            VisBestilling(knapNr);
            HentBestillingTilBetal(knapNr);

        }

        private void KnapBord5_Click(object sender, RoutedEventArgs e)
        {
            string knapNr = "5";
            VisBestilling(knapNr);
            HentBestillingTilBetal(knapNr);
        }

        string valgtBordNr = "";
        public void VisBestilling(string knapNr) //Maren / Bastian
        {
            double TotalBeløb;
            valgtBordNr = knapNr;
            string status = "";

            // Rydder oplysningerne fra det forrige bord, før det nye bord vises.
            ListBoxKasse.ItemsSource = null;
            LblSamletPris.Content = null;

            bool ledig = restaurant.TjekBordLedighed(knapNr);
            if(ledig)
            {
                status = "Bord: " + knapNr + "; Status: ledig";
                LblBordStatus.Content = status;
            }
           
            else
            {
                ListBoxKasse.ItemsSource = null;
                Bord bord = restaurant.FindBord(knapNr);
                if (bord.bestilling != null)
                {
                    Bestilling bestilling = bord.bestilling;
                    TotalBeløb = restaurant.UdregnPris(bestilling.bestillingsNr);
                    if (bestilling != null)
                    {
                        LblBordStatus.Content = status + "\n" +
                            "Voksne: " + bestilling.antalVoksne + " Børn: " + bestilling.antalBørn + "\n" +
                            "Tid tilbage: " + bestilling.TidTilbage();

                        ListBoxKasse.ItemsSource = bestilling.ListeBestilteRetter;
                        LblSamletPris.Content = "Samlet pris: " + TotalBeløb + " kr.";

                    }
                    else
                    {
                        LblBordStatus.Content = status;

                    }
                }
                status = "Bord: " + knapNr + " Status: optaget ";
                LblBordStatus.Content = status;
            }
        }

        private void KnapBetal_Click(object sender, RoutedEventArgs e) //Maren
        {
            // Læser den bestilling, som medarbejderen har valgt i listen.
            Bestilling valgtBestilling = (Bestilling)ListBoxTest.SelectedItem;
            if (valgtBestilling == null)
            {
                MessageBox.Show("Vælg en bestilling, der skal betales.");
                return;
            }

            bool accepterbestilling = restaurant.AcceptereBetaling(valgtBestilling.bestillingsNr);
            if (accepterbestilling)
            {
                // Fjerner den betalte bestilling fra kasselistens visning.
                ListTest.Remove(valgtBestilling);

                MessageBox.Show(
                "Antal bestillinger: " +
                restaurant.ListeBestilling.Count);
                if (valgtBestilling.bord != null)
                {
                    LblBordStatus.Content = "Bord: " + valgtBestilling.bord.bordNr + " Status: optaget";
                    LblRengøring.Content = "Bordet skal rengøres";
                }
                LblSamletPris.Content = null;
                ListBoxTest.ItemsSource = null;
                ListBoxTest.ItemsSource = ListTest;
                ListBoxKasse.ItemsSource = null;
            }
        }
        public void HentBestillingTilBetal(string knapNr) //Maren
        {
            // Viser kun bestillingen for det bord, der lige er valgt.
            ListBoxTest.ItemsSource = null;
            ListTest.Clear();
            

            Bord bord = restaurant.FindBord(knapNr);
            if (bord == null || bord.bestilling == null)
            {
                return;
            }

            Bestilling bestilling = bord.bestilling;
            // Undgår, at den samme bestilling vises flere gange i kasselisten.
            bool bestillingFindes = false;
            int i = 0;

            while (i < ListTest.Count)
            {
                if (ListTest[i].bestillingsNr == bestilling.bestillingsNr)
                {
                    bestillingFindes = true;
                }
                i++;
            }

            // Tilføjer bestillingen kun, hvis den ikke allerede findes i kasselisten.
            if (bestillingFindes == false)
            {
                ListTest.Add(bestilling);
            }

            ListBoxTest.ItemsSource = null;
            ListBoxTest.ItemsSource = ListTest;
        }

        private void KnapLogUd_Click(object sender, RoutedEventArgs e) //Maren
        {
            // Åbner forsiden med de samme restaurantdata og lukker kassesiden.
            Forside forside = new Forside(restaurant);
            forside.Show();
            this.Close();
        }

        private void KnapRengøring_Click(object sender, RoutedEventArgs e) //Maren
        {
            if (valgtBordNr == "")
            {
                MessageBox.Show("Vælg et bord først.");
                return;
            }

            Bord bord = restaurant.FindBord(valgtBordNr);
            if (bord == null)
            {
                MessageBox.Show("Bordet blev ikke fundet.");
                return;
            }

            //Ændre bordet fra optaget til ledigt, når rengøringen er udført.
            bord.ledig = true;
            LblBordStatus.Content = "Bord: " + valgtBordNr + "; Status: ledig";
            LblRengøring.Content = "Bordet er rengjort";
        }
    }
}
