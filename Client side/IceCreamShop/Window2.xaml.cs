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
    /// Interaction logic for Window2.xaml
    /// </summary>
    public partial class Window2 : Page
    {
       
        public Window2()
        {
            InitializeComponent();

        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            
            myFrame.Navigate(new CustomersList());
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new OrderList());
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new AddCustomer());
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new AddProduct());
        }

        private void MenuItem_Click_4(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new ProductList());
        }

        private void MenuItem_Click_5(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new AddMeal());
        }

        private void MenuItem_Click_6(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new MealList());
        }

        private void MenuItem_Click_7(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new AddIngredient());
        }

        private void MenuItem_Click_8(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new IngredientList());
        }

        private void MenuItem_Click_9(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new TypeIngredientList());
        }

        private void MenuItem_Click_10(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new AddTypeIngredient());
        }

        private void MenuItem_Click_11(object sender, RoutedEventArgs e)
        {
            Global.IsManagerUser = false;
            NavigationService myFram2 = NavigationService.GetNavigationService(this);
            myFram2.Navigate(new Password());
        }

        private void MenuItem_Click_12(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new UpdatePassword());
        }

        private void MenuItem_Click_13(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new Statistica());
        }

        private void MenuItem_Click_14(object sender, RoutedEventArgs e)
        {
            myFrame.Navigate(new AddOrder());

        }
    }
}
