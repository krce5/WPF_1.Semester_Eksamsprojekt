using System;
using System.Collections.Generic;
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
            Bord bord = restaurant.FindBord(knapNr);
            Bestilling bestilling = bord.bestilling;
            ListTest.Add(bestilling);
            //ListBoxTest.ItemsSource = ListTest;
            //ListBoxKasse.ItemsSource = ListTest;
        }
   

        private void KnapBord2_Click(object sender, RoutedEventArgs e)
        {
            string knapNr = "2";
            VisBestilling(knapNr);
        }

        private void KnapBord3_Click(object sender, RoutedEventArgs e) //Maren
        {
            string knapNr = "3";
            VisBestilling(knapNr);
        }

        private void KnapBord4_Click(object sender, RoutedEventArgs e)
        {
            string knapNr = "4";
            VisBestilling(knapNr);

        }

        private void KnapBord5_Click(object sender, RoutedEventArgs e)
        {
            string knapNr = "5";
            VisBestilling(knapNr);
        }

        string valgtBordNr = "";
        public Bestilling VisBestilling(string knapNr) //Maren / Bastian
        {
            double TotalBeløb;
            valgtBordNr = knapNr;
            string status = "";
            bool ledig = restaurant.TjekBordLedighed(knapNr);
            if(ledig)
            {
                status = "Bord: " + knapNr + "; Status: ledig";
            }
            else
            {
                status = "Bord: " + knapNr + " Status: optaget ";
            }

            ListBoxKasse.ItemsSource = null;
            Bord bord = restaurant.FindBord(knapNr);
            Bestilling bestilling = bord.bestilling;
            TotalBeløb = restaurant.UdregnPris(bestilling.bestillingsNr);
            if (bestilling != null)
            {
                LblBordStatus.Content = status + "\n" +
                    "Voksne: " + bestilling.antalVoksne + " Børn: " + bestilling.antalBørn + "\n" +
                    "Tid tilbage: " + bestilling.TidTilbage();

                ListBoxKasse.ItemsSource = bestilling.ListeBestilteRetter;
                LblSamletPris.Content = "Samlet pris: " + TotalBeløb + " kr.";
                return bestilling;
            }
            else
            {
                LblBordStatus.Content = status;
                return null;
            }
        
        }

        private void KnapBetal_Click(object sender, RoutedEventArgs e)
        {
            
            Bestilling bestilling = VisBestilling(knapNr);
            bool accepterbestilling = restaurant.AcceptereBetaling(bestilling.bestillingsNr);
        }
    }
}
