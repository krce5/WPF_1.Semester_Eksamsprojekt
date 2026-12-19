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
    /// Interaction logic for RetMenu.xaml
    /// </summary>
    public partial class RetMenu : Window // Tobias
    {
        Bestilling bestilling;
        BestillingsSide bestillingsSide;
        Restaurant restaurant;
        public RetMenu(Bestilling bestilling, BestillingsSide bestillingsSide, Restaurant restaurant)
        {
            InitializeComponent();
            this.bestilling = bestilling;
            this.bestillingsSide = bestillingsSide;
            this.restaurant = restaurant;
            ListBoxMenu.ItemsSource = restaurant.ListeRetter;
            //MessageBox.Show(restaurant.ListeRetter.Count.ToString());

        }
        private void KnapDrikkevarer_Click(object sender, RoutedEventArgs e)
        {
            int knapID = 1;
            ListBoxMenu.ItemsSource = null;
            ListBoxMenu.ItemsSource = restaurant.Filter(knapID);

        }

        private void KnapTilføj_Click(object sender, RoutedEventArgs e)
        {
            string Navn = TxtNavn.Text;
            string KategoriID = TxtKategori.Text;
            string Pris = TxtPris.Text;
            string KategoriIndhold = TxtBeskrivelse.Text;
            bool erFærdig = false;

            if (Navn == "" || KategoriID == "" || Pris == "" || KategoriIndhold == "")
            {
                LblBesked.Content = "Uldfyld alle felter.";
                LblBesked.Foreground = Brushes.Red;
            }
            else
            {

                double pris = Convert.ToDouble(Pris);
                int kategoriID = Int32.Parse(KategoriID);

                Retter ret = restaurant.OpretRet(Navn, kategoriID, pris, KategoriIndhold, erFærdig);
                restaurant.ListeRetter.Add(ret);

                ListBoxMenu.ItemsSource = null;
                ListBoxMenu.ItemsSource = restaurant.ListeRetter;
                TxtNavn.Text = null;
                TxtKategori.Text = null;
                TxtBeskrivelse.Text = null;
                TxtPris.Text = null;
                LblBesked.Content = "Retten er nu tilføjet til menuen";
                LblBesked.Foreground = Brushes.Black;
            }
        }

        private void KnapFjern_Click(object sender, RoutedEventArgs e)
        {
            Retter ValgtRet = (Retter)ListBoxMenu.SelectedItem;
            if (ValgtRet != null)
            {
                MessageBoxResult svar = MessageBox.Show(
                    "Er du sikker på, at du vil fjerne retten fra menuen?",
                    "Bekræft dit valg",
                    MessageBoxButton.OKCancel);

                if(svar== MessageBoxResult.OK)
                {
                    restaurant.ListeRetter.Remove(ValgtRet);

                    ListBoxMenu.ItemsSource = null;
                    ListBoxMenu.ItemsSource = restaurant.ListeRetter;
                }
            }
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

        private void KnapTilbage_Click(object sender, RoutedEventArgs e)
        {
            Køkkenside køkkenside = new Køkkenside(restaurant, bestilling, bestillingsSide);
            køkkenside.Show();
            this.Close();
        }
    }
}
