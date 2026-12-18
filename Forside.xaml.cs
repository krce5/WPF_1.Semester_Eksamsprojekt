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

            Bord b1 = new Bord();
            b1.bordNr = 1;
            b1.ledig = true;
            Bord b2 = new Bord();
            b2.bordNr = 2;
            b2.ledig = true;
            Bord b3 = new Bord();
            b3.bordNr = 3;
            b3.ledig = false;
            Bord b4 = new Bord();
            b4.bordNr = 4;
            b4.ledig = true;
            Bord b5 = new Bord();
            b5.bordNr = 5;
            b5.ledig = true;

            restaurant.ListeBord.Add(b1);
            restaurant.ListeBord.Add(b2);
            restaurant.ListeBord.Add(b3);
            restaurant.ListeBord.Add(b4);
            restaurant.ListeBord.Add(b5);

            Medarbejder m1 = new Medarbejder();
            m1.brugernavn = "Carlos";
            m1.adgangskode = "123";
            m1.type = 1;
            Medarbejder m2 = new Medarbejder();
            m2.brugernavn = "Svend";
            m2.adgangskode = "456";
            m2.type = 2;
            Medarbejder m3 = new Medarbejder();
            m3.brugernavn = "Hanne";
            m3.adgangskode = "789";
            m3.type = 3;

            restaurant.ListeMedarbejder.Add(m1);
            restaurant.ListeMedarbejder.Add(m2);
            restaurant.ListeMedarbejder.Add(m3);

        }

        public Forside(Restaurant restaurant) //kristine
        {
            InitializeComponent();
            this.restaurant = restaurant; //her indlæser vi alt data, der er gemt i restaurant objektet
        }

        private void KnapBegyndBestilling_Click(object sender, RoutedEventArgs e) //Bastian
        {
            string kundensBordNr = TXTBordNr.Text;
            
            string AntalBørn = TXTAntalBørn.Text;
            string AntalVoksne = TXTAntalVoksne.Text;

            //bool bestillingBegyndt = restaurant.StartBestilling(AntalVoksne, AntalBørn, kundensBordNr);
            Bestilling bestilling = restaurant.StartBestilling(AntalVoksne, AntalBørn, kundensBordNr);

            if(bestilling != null)
            {
                restaurant.GemBestillingerSomTxt2();
                BestillingsSide bestillingsSide = new BestillingsSide(restaurant, bestilling);
                bestillingsSide.Show();
                this.Close();    
            }
            else
            {
                LBLPriser.Content = "putrhtrjhhha";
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