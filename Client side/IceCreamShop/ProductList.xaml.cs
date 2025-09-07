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
    //* <summary>*/
    /// Interaction logic for ProductList.xaml
    /// </summary>
    public partial class ProductList : Page
    {
        List<Product> list = new List<Product>();
        Product product = new Product();
        public ProductList()
        {
            InitializeComponent();
            list = Global.sharat.GetAllProducts().Where(x => x.Active).ToList();
            LVSProduct.ItemsSource = list;
            check.IsChecked = true;
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //list = Global.sharat.GetAllProducts();
            //LVSProduct.ItemsSource = list;
            //////טעינת הליסטויו ברשימת המוצרים הפעילים
            ////list = Global.sharat.GetActivProducts().Where(x=>x.Active).ToList();
            ////LVSProduct.ItemsSource = list;
            //////LVSProduct.ItemsSource= Global.sharat.GetAllProducts();
            txtmessenge.Text = "כמות המוצרים" + " " + list.Count().ToString();
        }


        private void LVSProduct_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LVSProduct.ItemsSource = Global.sharat.GetAllProducts().Where(x => (x.ProductName + "" + x.Price + " " + x.ProductCode).StartsWith(txtSearch.Text) || (x.Price + " " + x.ProductName+" "+ x.ProductCode).StartsWith(txtSearch.Text) || ( x.ProductCode + " " + x.Price + " " + x.ProductName).StartsWith(txtSearch.Text)).ToList();
            txtmessenge.Text = "כמות המוצרים" + " " + Global.sharat.GetAllProducts().Where(x => (x.ProductName + "" + x.Price + " " + x.ProductCode).StartsWith(txtSearch.Text) || (x.Price + " " + x.ProductName + " " + x.ProductCode).StartsWith(txtSearch.Text) || (x.ProductCode + " " + x.Price + " " + x.ProductName).StartsWith(txtSearch.Text))
            .Count().ToString();

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new AddProduct());
        }

        //private void delete_Click(object sender, RoutedEventArgs e)
        //{
        //    Product p = LVSProduct.SelectedItem as Product;
        //    MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך\nלמחוק את המוצר מהרשימה", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
        //    if (result == MessageBoxResult.No) return;

        //    bool x = Global.sharat.DeleteProduct(p);
        //    this.NavigationService.Navigate(new ProductList());
        //}

        private void LVSProduct_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Product p = LVSProduct.SelectedItem as Product;
            NavigationService myFrame = NavigationService.GetNavigationService(this);
            myFrame.Navigate(new AddProduct(p));
        }

        private void active_Click(object sender, RoutedEventArgs e)
        {
            this.product= LVSProduct.SelectedItem as Product;
            MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך\n לבטל את פעילות המוצר ", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
            if (result == MessageBoxResult.No) return;
            product.Active = false;
            bool b = Global.sharat.UpdateProducts(product);
            if(b)
            {
                NavigationService myFrame = NavigationService.GetNavigationService(this);
                myFrame.Navigate(new ProductList());
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            list = Global.sharat.GetAllProducts().Where(x=>x.Active).ToList();
            LVSProduct.ItemsSource = list;
            txtmessenge.Text = "כמות הרכיבים" + " " + Global.sharat.GetAllProducts().Where(x => x.Active).Count().ToString();
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            list = Global.sharat.GetAllProducts();
            LVSProduct.ItemsSource = list;
            txtmessenge.Text = "כמות הרכיבים" + " " + Global.sharat.GetAllProducts().Count().ToString();

        }
    }
}