using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

//Mobprogrammering: vi har kodet alt sammen.
//Navnene i kommentarerne repræsentere personen, der har skrivet koden.

namespace WPF_1.Semester_Eksamsprojekt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Forside : Window
    {
        Restaurant restaurant;
        Bestilling bestilling;
        BestillingsSide bestillingsSide;

        public Forside() //Bastian
        {
            InitializeComponent();
            this.restaurant = new Restaurant(); //her laver vi restaurant objektet og gemmer alt
            this.bestilling = bestilling;
            this.bestillingsSide = bestillingsSide;

        }

        public Forside(Restaurant restaurant) //Kristine
        {
            InitializeComponent();
            this.restaurant = restaurant; //her indlæser vi alt data, der er gemt i restaurant objektet
        }

        private void KnapBegyndBestilling_Click(object sender, RoutedEventArgs e) //Bastian
        {
            string kundensBordNr = TXTBordNr.Text;
            string AntalBørn = TXTAntalBørn.Text;
            string AntalVoksne = TXTAntalVoksne.Text;

            if (kundensBordNr == "" || AntalVoksne == "" || AntalBørn == "" )
            {
                LblBesked.Content = "Udfyld alle felter.";
                LblBesked.Foreground = Brushes.Red;
            }
            else
            {
                //bool bestillingBegyndt = restaurant.StartBestilling(AntalVoksne, AntalBørn, kundensBordNr);
                Bestilling bestilling = restaurant.StartBestilling(AntalVoksne, AntalBørn, kundensBordNr);

                if (bestilling != null)
                {
                    restaurant.GemBestillingerSomTxt2();
                    BestillingsSide bestillingsSide = new BestillingsSide(restaurant, bestilling);
                    bestillingsSide.Show();
                    this.Close();
                }
                else
                {
                    LblBesked.Content = "Bordet er optaget. Prøv en anden.";
                    LblBesked.Foreground = Brushes.Red;
                }
            }
        }

        private void KnapKasse_Click(object sender, RoutedEventArgs e) //Maren
        {
            Log_Ind logind = new Log_Ind(restaurant, bestilling, bestillingsSide);
            logind.Show();
            this.Close();
        }

        private void KnapKøkken_Click(object sender, RoutedEventArgs e) //Maren
        {
            Log_Ind logind = new Log_Ind(restaurant, bestilling, bestillingsSide);
            logind.Show();
            this.Close();
        }
    }
}