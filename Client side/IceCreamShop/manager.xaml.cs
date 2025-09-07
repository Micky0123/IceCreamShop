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
    /// Interaction logic for manager.xaml
    /// </summary>
    public partial class manager : Page
    {
        List<MyOrders> list = new List<MyOrders>();
        MyOrders myOrders = new MyOrders();
        public manager(string id)
        {
            InitializeComponent();
            LVSAmount.ItemsSource = Global.sharat.GetOrderByCodeCustomer1(Global.CustomerUser.CustomerId);
            list = Global.sharat.GetOrderByCodeCustomer1(id).ToList();
        }
        //פרוט הזמנה יחידה
        //public manager(string id, PageOK oK)
        //{
        //    InitializeComponent();
        //    myOrders = ((Global.sharat.GetAllOrder().LastOrDefault() as MyOrders));
        //    LVSAmount.ItemsSource = myOrders.ToString();
        //}

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LVSAmount.ItemsSource = Global.sharat.GetOrderByCodeCustomer1(Global.CustomerUser.CustomerId);
        }
        private void LVSAmount_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            myFrameM.Navigate(new UserControl18(LVSAmount.SelectedItem as MyOrders));
            myFrameP.Navigate(new ShowProduct(LVSAmount.SelectedItem as MyOrders));
        }


    }
}
