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
    /// Interaction logic for ShowMeal.xaml
    /// </summary>
    public partial class ShowMeal : Page
    {
        List<MyOrders> list = new List<MyOrders>();
        public ShowMeal(string id)
        {
            InitializeComponent();
            list = Global.sharat.GetOrderByCodeCustomer1(id).ToList();
            foreach (var item in list)
            {
                //    gridMeal.Children.Add(new UCMeal(item));
            }
        }
        }
}
