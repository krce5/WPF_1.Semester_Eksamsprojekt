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
    /// Interaction logic for Køkkenside.xaml
    /// </summary>
    public partial class Køkkenside : Window // Tobias
    {
        private Restaurant restaurant;
        Bestilling bestilling;
        BestillingsSide bestillingsSide;
        public List<Retter> ListeRetterKlar = new List<Retter>();
        //public Køkkenside()
        //{
        //    InitializeComponent();
        //    this.restaurant = new Restaurant();
           
        //}
        public Køkkenside(Restaurant restaurant, Bestilling bestilling, BestillingsSide bestillingside)
        {
            InitializeComponent();
            this.restaurant = restaurant;
            this.bestilling = bestilling;
            this.bestillingsSide = bestillingside;
            ListBoxSeBord.ItemsSource = restaurant.ListeBord;
            //MessageBox.Show(restaurant.ListeRetter.Count.ToString());
        }

        private void KnapLogUd_Click(object sender, RoutedEventArgs e) 
        {
            Forside forside = new Forside(restaurant);
            forside.Show();
            this.Close();
        }

        private void KnapVisRetter_Click(object sender, RoutedEventArgs e) 
        {
            Bord valgteBord = (Bord)ListBoxSeBord.SelectedItem;
            string valgteBordNr = Convert.ToString(valgteBord.bordNr);
            bool erBordOptaget = restaurant.TjekBordLedighed(valgteBordNr);
            if (erBordOptaget == false)
            {
                ListeRetterKlar = restaurant.VisIkkeFærdigeRetter(valgteBord.bordNr);
                ListBoxRetter.ItemsSource = null;
                ListBoxRetter.ItemsSource = ListeRetterKlar;
                LblBesked.Content = null;
            }
            else
            {
                LblBesked.Content = "Bordet er tom.";
                ListBoxRetter.ItemsSource = null;
            }
        }

        private void KnapMærkerSomFærdig_Click(object sender, RoutedEventArgs e)
        {
            Retter ValgteRet = (Retter)ListBoxRetter.SelectedItem;
            if (ValgteRet != null)
            {
                ValgteRet.erFærdig = true;
                ListeRetterKlar.Remove(ValgteRet);
                ListBoxRetter.ItemsSource = null;
                ListBoxRetter.ItemsSource = ListeRetterKlar;
            }
        }

        private void KnapRedigerMenu_Click(object sender, RoutedEventArgs e)
        {
            RetMenu retMenu = new RetMenu(bestilling, bestillingsSide, restaurant);
            retMenu.Show();
            this.Close();
        }
    }
}
