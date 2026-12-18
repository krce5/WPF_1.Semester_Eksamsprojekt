using System;
using System.Collections.Generic;
using System.Drawing.Printing;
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
//Bastian
namespace WPF_1.Semester_Eksamsprojekt
{
    /// <summary>
    /// Interaction logic for Log_Ind.xaml
    /// </summary>
    public partial class Log_Ind : Window
    {
        private Restaurant restaurant;
        private Bestilling bestilling;
        private BestillingsSide bestillingsSide;
        private string brugernavn = "";
        private string adgangskode = "";
        private int type;
        public Log_Ind(Restaurant restaurant, Bestilling bestilling, BestillingsSide bestillingsSide)
        {
            InitializeComponent();
            this.restaurant = restaurant;
            this.bestilling = bestilling;
            this.bestillingsSide = bestillingsSide;
        }

        private void KnapLogInd_Click(object sender, RoutedEventArgs e)
        {
            string Brugernavn = TxtBrugernavn.Text;
            string Adgangskode = TxtAdgangskode.Text;
            int Type = restaurant.LogInd(Brugernavn, Adgangskode);
            if (Type == 1)
            {
                Køkkenside køkkenside = new Køkkenside(restaurant, bestilling, bestillingsSide);
                køkkenside.Show();
                this.Close();

            }
            else if (Type == 2)
            {
                Kasseside kasseside = new Kasseside(restaurant);
                kasseside.Show();
                this.Close();
            }
            else 
            {
                LblFejlBesked.Content = "Forkert brugernavn eller adgangskode";
                LblFejlBesked.Foreground = Brushes.Red;
            }
            
        }

        private void KnapTilbage_Click(object sender, RoutedEventArgs e)
        {
            Forside forside = new Forside();
            forside.Show();
            this.Close();
        }
    }
}
