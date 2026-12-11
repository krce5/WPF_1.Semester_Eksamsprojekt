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
        public Kasseside(Restaurant restaurant)
        {
            InitializeComponent();
            this.restaurant = restaurant;
            
        }

        private void KnapBord1_Click(object sender, RoutedEventArgs e)
        {
            bool findledighed = false;
            string knapNr = "1";
            string GemBordNr = restaurant.FindBordNR(knapNr);
            bool bordLedighed = restaurant.TjekBordLedighed(knapNr);
            LblVoksneBørnTid.Content = "Bord: " + knapNr + " Status: " + bordLedighed;
            
        }
        private void KnapBord3_Click(object sender, RoutedEventArgs e)
        {
            bool findledighed = false;
            string knapNr = "3";
            string GemBordNr = restaurant.FindBordNR(knapNr);
            bool bordLedighed = restaurant.TjekBordLedighed(knapNr);
            LBLbord3.Content = "ledighed: " + bordLedighed;
        }
    }
}
