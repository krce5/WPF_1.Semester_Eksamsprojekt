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

namespace WPF_1.Semester_Eksamsprojekt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Forside : Window
    {
        Restaurant restaurant = new Restaurant();

        public Forside()
        {
            InitializeComponent();

            Bord b1 = new Bord();
            b1.bordNr = 1;
            b1.ledig = true;
            Bord b2 = new Bord();
            b2.bordNr = 2;
            b2.ledig = true;
            Bord b3 = new Bord();
            b3.bordNr = 3;
            b3.ledig = false;

            restaurant.ListeBord.Add(b1);
            restaurant.ListeBord.Add(b2);
            restaurant.ListeBord.Add(b3);

        }

        private void KnapBegyndBestilling_Click(object sender, RoutedEventArgs e)
        {
            string kundensBordNr = TXTBordNr.Text;
            

            string AntalBørn = TXTAntalBørn.Text;
            string AntalVoksne = TXTAntalVoksne.Text;
           
            bool test = restaurant.StartBestilling(AntalVoksne, AntalBørn, kundensBordNr);

            if(test)
            {
                LBLPriser.Content = "gå hjem nu"; //alle giver dette FIX!!!!!!!!!!!!!
                
            }
            else
            {
                LBLPriser.Content = "putrhtrjhhha";
            }
        }
    }
}