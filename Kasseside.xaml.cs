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

        private void KnapBetal_Click(object sender, RoutedEventArgs e)
        {
            Bestilling ValgtBesstilling = (Bestilling)ListBoxTest.SelectedItem;
            bool accepterbestilling = restaurant.AcceptereBetaling(ValgtBesstilling.bestillingsNr);
            if(accepterbestilling == true)
            {
                ListTest.Remove(ValgtBesstilling);
                restaurant.ListeBestilling.Remove(ValgtBesstilling);
                
                MessageBox.Show(
                "Antal bestillinger: " +
                restaurant.ListeBestilling.Count);
                LblBordStatus.Content = null;
                LblSamletPris.Content = null;
                ListBoxTest.ItemsSource = null;
                ListBoxKasse.ItemsSource = null;
            }
        }
        public void HentBestillingTilBetal(string knapNr)
        {
            Bord bord = restaurant.FindBord(knapNr);
            Bestilling bestilling = bord.bestilling;
            ListTest.Add(bestilling);
            ListBoxTest.ItemsSource = ListTest;
        }

        private void KnapLogUd_Click(object sender, RoutedEventArgs e)
        {

        }

        private void KnapRengøring_Click(object sender, RoutedEventArgs e)
        {
            //Bord bord = restaurant.FindBord(bordNr);
        }
    }
}
