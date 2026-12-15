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
//Kristine

namespace WPF_1.Semester_Eksamsprojekt
{
    /// <summary>
    /// Interaction logic for BestillingsSide.xaml
    /// </summary>
    public partial class BestillingsSide : Window
    {
        private Restaurant restaurant;
        private Bestilling bestilling;

        List<Retter> ListeAktuelleRetter = new List<Retter>();
        public BestillingsSide(Restaurant restaurant, Bestilling bestilling)
        {
            InitializeComponent();
            this.restaurant = restaurant;
            this.bestilling = bestilling;

            //kategorier
            //Drikkervarer = 1, Sæson = 2, Kød uden fisk = 3, Fisk = 4, Vegetar = 5, Børnevenlige = 6,

            Retter r1 = new Retter { kategoriID= 1, navn="Coca cola zero", indhold="Lækkert sukkerfri læskedrink", pris= 40 };
            Retter r2 = new Retter { kategoriID = 5, navn = "Hosomaki", indhold = "Hosomaki sushi uden fisk", pris = 0 };
            Retter r3 = new Retter { kategoriID = 6, navn = "Pølser med pomfritter", indhold = "2 små pølser og pomfritter i børnestørrelset", pris = 0 };
            Retter r4 = new Retter { kategoriID = 2, navn = "Pho Bo Suppe", indhold = "Vietnamesisk nudel suppe med langtidskogt fond, oksekød og oksekødskugler. Serveres med frisk grønt og urter.", pris = 0 };
            Retter r5 = new Retter { kategoriID = 3, navn = "Uramaki Savory Bite", indhold = "Crispy chicken med agurk, purløg, chilli mayo, teriyaki & kimchi-sesam", pris = 0 };
            Retter r6 = new Retter { kategoriID = 4, navn = "Nudler med tofu og rejer", indhold = "Friske grønt, teriyaki sovs og edamame bønner.", pris = 0 };

            restaurant.ListeRetter.Add(r1);
            restaurant.ListeRetter.Add(r2);
            restaurant.ListeRetter.Add(r3);
            restaurant.ListeRetter.Add(r4);
            restaurant.ListeRetter.Add(r5);
            restaurant.ListeRetter.Add(r6);

            ListBoxMenu.ItemsSource = restaurant.ListeRetter;

        }

        private void KnapTilbage_Click(object sender, RoutedEventArgs e)
        {
            //husk at tilføje et eller andet advarsel til brugeren ELLER slet den senere
            Forside forside = new Forside(restaurant);
            forside.Show();
            this.Close();
        }

        public void KnapDrikkevarer_Click(object sender, RoutedEventArgs e)
        {
            int knapID = 1;
            ListBoxMenu.ItemsSource = null;
            ListBoxMenu.ItemsSource = restaurant.Filter(knapID);
        }

        private void KnapSæson_Click(object sender, RoutedEventArgs e)
        {
            int knapID = 2;
            ListBoxMenu.ItemsSource = null;
            ListBoxMenu.ItemsSource = restaurant.Filter(knapID);
        }

        private void KnapKød_Click(object sender, RoutedEventArgs e)
        {
            int knapID = 3;
            ListBoxMenu.ItemsSource = null;
            ListBoxMenu.ItemsSource = restaurant.Filter(knapID);
        }

        private void KnapFisk_Click(object sender, RoutedEventArgs e)
        {
            int knapID = 4;
            ListBoxMenu.ItemsSource = null;
            ListBoxMenu.ItemsSource = restaurant.Filter(knapID);
        }

        private void KnapVegetar_Click(object sender, RoutedEventArgs e)
        {
            int knapID = 5;
            ListBoxMenu.ItemsSource = null;
            ListBoxMenu.ItemsSource = restaurant.Filter(knapID);
        }

        private void KnapBørn_Click(object sender, RoutedEventArgs e)
        {
            int knapID = 6;
            ListBoxMenu.ItemsSource = null;
            ListBoxMenu.ItemsSource = restaurant.Filter(knapID);
        }

        private void KnapTilføj_Click(object sender, RoutedEventArgs e)
        {
            Retter valgteRet = (Retter) ListBoxMenu.SelectedItem;
            ListeAktuelleRetter.Add(valgteRet);
            ListBoxBOversigt.ItemsSource = null;
            ListBoxBOversigt.ItemsSource = ListeAktuelleRetter;
            LblBesked2.Content = null;
        }

        private void KnapFjern_Click(object sender, RoutedEventArgs e)
        {
            Retter valgteRet = (Retter)ListBoxBOversigt.SelectedItem;
            ListeAktuelleRetter.Remove(valgteRet);
            ListBoxBOversigt.ItemsSource = null;
            ListBoxBOversigt.ItemsSource = ListeAktuelleRetter;
        }

        private void KnapBestil_Click(object sender, RoutedEventArgs e)
        {
            bool svar = restaurant.OpdaterBestilling(bestilling.bestillingsNr, ListeAktuelleRetter);
            if (svar)
            {
                ListeAktuelleRetter.Clear();
                ListBoxBOversigt.ItemsSource = null;
                ListBoxBOversigt.ItemsSource = ListeAktuelleRetter;
                restaurant.GemBestillingerSomTxt2();
                LblBesked2.Content = "Din bestilling er på vej.";
            }
            else
            {
                LblBesked2.Content = "Bestilling ikke fundet.";
            }
        }

        private void KnapVisOrdre_Click(object sender, RoutedEventArgs e)
        {
            string ordreOversigt = restaurant.UdskrivOrdre(bestilling.bestillingsNr);
            MessageBox.Show(ordreOversigt);
        }
    }
}
