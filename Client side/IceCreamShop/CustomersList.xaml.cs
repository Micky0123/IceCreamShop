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
    /// Interaction logic for CustomersList.xaml
    /// </summary>
    public partial class CustomersList : Page

    {
        List<Customers> list = new List<Customers>();
        public CustomersList()
        {
            InitializeComponent();
            list = Global.sharat.GetCustomersByOrder().ToList();
        }

        private void LVScustomer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Customers c = LVScustomer.SelectedItem as Customers;
            //NavigationService nav = NavigationService.GetNavigationService(this);
            //nav.Navigate(new AddCustomer(c));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //LVScustomer.ItemsSource = Global.sharat.GetCustomersByOrder();
            list = Global.sharat.GetCustomersByOrder();
            LVScustomer.ItemsSource = list;
            txtmessenge.Text = "כמות הלקוחות" + " " + list.Count().ToString();

        }

        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    //string firstName = txtFN.Text;
        //    //string lastName = txtLN.Text;
        //    //string phone = txtP.Text;

        //    //LVScustomer.ItemsSource = Global.sharat.GetAllCustomers().Where(c => (string.IsNullOrEmpty(firstName) || c.PrivateName.Contains(firstName)) &&
        //    //                                                       (string.IsNullOrEmpty(lastName) || c.LastName.Contains(lastName)) &&
        //    //                                                       (string.IsNullOrEmpty(phone) || c.Phone.ToString().Contains(phone))).ToList();
        //}

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new AddCustomer());
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LVScustomer.ItemsSource = Global.sharat.GetAllCustomers().Where(x => (x.PrivateName + "" + x.LastName + "" + x.Phone + "" + x.CustomerCode + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.LastName + "" + x.PrivateName + "" + x.Phone + "" + x.CustomerCode + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.CustomerCode + "" + x.PrivateName+ "" + x.Phone + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.Phone + "" + x.PrivateName + "" +  x.LastName + "" + x.CustomerCode + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.Phone + "" + x.PrivateName + ""+ x.LastName + "" + x.CustomerCode + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.CustomerId + " "+ x.PrivateName + "" + x.LastName + "" + x.Phone + "" + x.CustomerCode).StartsWith(txtSearch.Text)).ToList();

             txtmessenge.Text = "כמות הלקוחות" + " "+  Global.sharat.GetAllCustomers().Where(x => (x.PrivateName + "" + x.LastName + ""  + x.Phone + "" + x.CustomerCode + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.LastName + "" + x.PrivateName + "" + x.Phone + "" + x.CustomerCode + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.CustomerCode + "" + x.PrivateName + + x.Phone + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.Phone + "" + x.PrivateName + "" + x.LastName + "" + x.CustomerCode + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.Phone + "" + x.PrivateName + "" + x.LastName + "" + x.CustomerCode + " " + x.CustomerId).StartsWith(txtSearch.Text) ||
            (x.CustomerId + " " + x.PrivateName + "" + x.LastName + "" + x.Phone + "" + x.CustomerCode).StartsWith(txtSearch.Text)).Count().ToString();



        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            Customers c = LVScustomer.SelectedItem as Customers;
            MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך\nלמחוק את הלקוח מהרשימה", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
            if (result == MessageBoxResult.No) return;
          
            bool x = Global.sharat.DeleteCustomer(c);
            this.NavigationService.Navigate(new CustomersList());

        }

        private void LVScustomer_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Customers c = LVScustomer.SelectedItem as Customers;
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new AddCustomer(c,false));
        }
    }
}
