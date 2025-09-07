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
    /// Interaction logic for UserControl18.xaml
    /// </summary>
    public partial class UserControl18 : Page
    {
        //List<DetailMeal> list = new List<DetailMeal>();
        public UserControl18(MyOrders o)
        {
            InitializeComponent();
            //list = Global.sharat.DetailMealToOrder(o).ToList();
            LVSDetailTypeIng.ItemsSource = Global.sharat.DetailMealToOrder(o);
            
        }

        //private void Page_Loaded(object sender, RoutedEventArgs e )
        //{
        //    LVSDetailTypeIng.ItemsSource = Global.sharat.GetAllDetailMeals();
        //}
    }
}
