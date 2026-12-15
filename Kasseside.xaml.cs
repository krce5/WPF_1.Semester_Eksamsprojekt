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
        public Kasseside(Restaurant restaurant) //Tobias
        {
            InitializeComponent();
            this.restaurant = restaurant;
            
        }

        private void KnapBord1_Click(object sender, RoutedEventArgs e) //Maren
        {
            bool findledighed = false;
            string knapNr = "1";
            string GemBordNr = restaurant.FindBordNR(knapNr);
            bool bordLedighed = restaurant.TjekBordLedighed(knapNr);

            LblBordStatus.Content = "Bord: " + knapNr + " Status: " + bordLedighed;   
        }
   

        private void KnapBord2_Click(object sender, RoutedEventArgs e)
        {
            bool findledighed = false;
            string knapNr = "2";
            string GemBordNr = restaurant.FindBordNR(knapNr);
            bool bordLedighed = restaurant.TjekBordLedighed(knapNr);
            LblBordStatus.Content = "Bord: " + knapNr + " Status: " + bordLedighed;
        }

        private void KnapBord3_Click(object sender, RoutedEventArgs e) //Maren
        {
            bool findledighed = false;
            string knapNr = "3";
            string GemBordNr = restaurant.FindBordNR(knapNr);
            bool bordLedighed = restaurant.TjekBordLedighed(knapNr);
            LblBordStatus.Content = "Bord: " + knapNr + " Status: " + bordLedighed;
        }

        private void KnapBord4_Click(object sender, RoutedEventArgs e)
        {
            bool findledighed = false;
            string knapNr = "4";
            string GemBordNr = restaurant.FindBordNR(knapNr);
            bool bordLedighed = restaurant.TjekBordLedighed(knapNr);
            LblBordStatus.Content = "Bord: " + knapNr + " Status: " + bordLedighed;

        }

        private void KnapBord5_Click(object sender, RoutedEventArgs e)
        {
            bool findledighed = false;
            string knapNr = "5";
            string GemBordNr = restaurant.FindBordNR(knapNr);
            bool bordLedighed = restaurant.TjekBordLedighed(knapNr);
            LblBordStatus.Content = "Bord: " + knapNr + " Status: " + bordLedighed;
        }

        string valgtBordNr = "";
        private void VisBestilling(string knapNr)
        {
            valgtBordNr = knapNr;
            string status = "";
            bool ledig = restaurant.TjekBordLedighed(knapNr);
            if(ledig)
            {
                status = "Bord: " + knapNr + " Status: " + ledig ;
            }
            else
            {
                status = "Bord: " + knapNr + " Status: " + ledig;
            }

            ListBoxKasse.ItemsSource = null;
            Bord bord = restaurant.FindBord(knapNr);
            Bestilling bestilling = bord.bestilling;

            if(bestilling != null)
            {
                LblBordStatus.Content = status + "\n" +
                    "Voksne: " + bestilling.antalVoksne + "Børn: " + bestilling.antalBørn + "\n" +
                    "Tid tilbage: " + bestilling.TidTilbage();

                ListBoxKasse.ItemsSource = bestilling.ListeBestilteRetter;
            }
            else
            {
                LblBordStatus.Content = status;
            }
        
        }
    }
}
