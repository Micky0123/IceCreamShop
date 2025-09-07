using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using IceCreamShop.ServiceReference1;

namespace IceCreamShop
{
    /// <summary>
    /// Interaction logic for Pay.xaml
    /// </summary>
    public partial class Pay : Page
    {
        Customers c = null;
        CustomerEnter CustomerEnter;
        string pay;
        public Pay(Customers cus, CustomerEnter customerEnter)
        {
            InitializeComponent();
            this.c = cus;
            this.DataContext = cus;
            this.CustomerEnter = customerEnter;
        }

        private void order_Click(object sender, RoutedEventArgs e)
        {
            if (pay != null)
            {
                NavigationService nav = NavigationService.GetNavigationService(this);
                nav.Navigate(new CustomerDetail(c, CustomerEnter, pay));
            }
            else
                need.Visibility = Visibility.Visible;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new CustomerEnter());
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            //Global.CustomerUser.PaymentMethod = "אשראי";
            pay = "אשראי";
            //bool x = Global.sharat.UpdateCustomers(Global.CustomerUser);
            need.Visibility = Visibility.Collapsed;
        }

        private void RadioButton_Checked_1(object sender, RoutedEventArgs e)
        {
            //Global.CustomerUser.PaymentMethod = "מזומן";
            //bool x = Global.sharat.UpdateCustomers(Global.CustomerUser);
            pay = "מזומן";
            need.Visibility = Visibility.Collapsed;
        }
    }
}
