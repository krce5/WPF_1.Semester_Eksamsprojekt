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

namespace WPF_1.Semester_Eksamsprojekt
{
    /// <summary>
    /// Interaction logic for Kasseside.xaml
    /// </summary>
    public partial class Kasseside : Window
    {
        Restaurant restaurant;
        public Kasseside(Restaurant restaurant, string bordNr)
        {
            InitializeComponent();
            this.restaurant = restaurant;
            
        }

        private void KnapBord1_Click(object sender, RoutedEventArgs e)
        {
            string knapBordNr = "1";
            Bord bord = restaurant.FindBord(bordNr);          

        }
    }
}
