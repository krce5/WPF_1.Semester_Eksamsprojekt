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
    /// Interaction logic for RetMenu.xaml
    /// </summary>
    public partial class RetMenu : Window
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
   
        }
        public RetMenu(Restaurant restaurant, Bestilling bestilling, BestillingsSide bestillingsSide) 
        {
            InitializeComponent();
            this.restaurant = restaurant; 
            this.bestilling = bestilling;
            this.bestillingsSide = bestillingsSide;
            ListBoxMenu.ItemsSource = restaurant.ListeRetter;
        }

        private void KnapDrikkevarer_Click(object sender, RoutedEventArgs e)
        {
            int knapID = 1;
            ListBoxMenu.ItemsSource = null;
            ListBoxMenu.ItemsSource = restaurant.Filter(knapID);
        }

        private void KnapTilføj_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
