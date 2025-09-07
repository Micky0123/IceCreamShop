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
    /// Interaction logic for PageOK.xaml
    /// </summary>
    public partial class PageOK : Page
    {
        public PageOK()
        {
            InitializeComponent();
        }

        private void ok_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new Password());
        }

        //private void toSee_Click(object sender, RoutedEventArgs e)
        //{
        //    NavigationService nav = NavigationService.GetNavigationService(this);
        //    nav.Navigate(new ShowThisOrder(Global.CustomerUser.CustomerId));
        //}

        private void last_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new OrderList(Global.CustomerUser.CustomerId));
        }
    }
}
