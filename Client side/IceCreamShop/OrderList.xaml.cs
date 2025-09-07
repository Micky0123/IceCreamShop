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
    /// Interaction logic for OrderList.xaml
    /// </summary>
    public partial class OrderList : Page
    {
        List<MyOrders> list = new List<MyOrders>();
        DetailMeal detailMeal =new DetailMeal();
        List<DetailProduct> detailProducts = new List<DetailProduct>();
       
       double sum = new int();
        Customers customers;
        MyOrders myOrders;
        public OrderList()
        {
            InitializeComponent();
            list = Global.sharat.GetAllOrder().ToList();
            LVSOrder.ItemsSource = Global.sharat.GetAllOrder();
            this.customers = new Customers();
            //this.DataContext = customers;
            this.myOrders = new MyOrders();
            this.DataContext = myOrders;
            foreach(MyOrders item in list)
            {
                sum += item.FinalPrice;
            }
            all.Text = "סכום כולל של כל ההזמנות הוא" + " "+sum;

        }
        public OrderList(string id)
        {
            InitializeComponent();
            list = Global.sharat.GetOrderByCodeCustomer1(id).ToList();
            LVSOrder.ItemsSource = list;
            this.customers = Global.CustomerUser;
            //this.DataContext = customers;
            this.myOrders = new MyOrders();
            this.DataContext = myOrders;
            cus.Text = "שלום" + " " + customers.PrivateName + "" + customers.LastName;
           @out.Visibility = Visibility.Visible;
        }

        private void LVSOrder_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
         
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //LVSOrder.ItemsSource = Global.sharat.GetAllOrder();
            txtmessenge.Text = "כמות ההזמנות" + " " + list.Count().ToString();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {

            LVSOrder.ItemsSource = Global.sharat.GetAllOrder().Where(x => (x.CustomerCode + "" + x.ExtensionData + " "+x.FinalPrice+" "+x.OrderCode+ " "+x.CustomerCode.PrivateName+" "+x.CustomerCode.LastName).StartsWith(txtSearch.Text) ||
            (x.CustomerCode.LastName + " " + x.ExtensionData + "" + x.CustomerCode + " " + x.FinalPrice + " " + x.OrderCode + " " + x.CustomerCode.PrivateName ).StartsWith(txtSearch.Text) ||
            (x.CustomerCode.PrivateName + " " + x.ExtensionData + "" + x.CustomerCode + " " + x.FinalPrice + " " + x.OrderCode + " " + x.CustomerCode.LastName).StartsWith(txtSearch.Text) ||
            (x.ExtensionData + "" + x.CustomerCode + " " + x.FinalPrice + " " + x.OrderCode + " " + x.CustomerCode.PrivateName + " " + x.CustomerCode.LastName).StartsWith(txtSearch.Text) ||
            (x.FinalPrice + "" + x.ExtensionData + " " + x.CustomerCode + " " + x.OrderCode + " " + x.CustomerCode.PrivateName + " " + x.CustomerCode.LastName).StartsWith(txtSearch.Text) ||
            (x.OrderCode + "" + x.ExtensionData + " " + x.FinalPrice + " " + x.CustomerCode + " " + x.CustomerCode.PrivateName + " " + x.CustomerCode.LastName).StartsWith(txtSearch.Text)).ToList();


            txtmessenge.Text = "כמות ההזמנות" + " " + Global.sharat.GetAllOrder().Where(x => (x.CustomerCode + "" + x.ExtensionData + " " + x.FinalPrice + " " + x.OrderCode + " " + x.CustomerCode.PrivateName + " " + x.CustomerCode.LastName).StartsWith(txtSearch.Text) ||
            (x.CustomerCode.LastName + " " + x.ExtensionData + "" + x.CustomerCode + " " + x.FinalPrice + " " + x.OrderCode + " " + x.CustomerCode.PrivateName).StartsWith(txtSearch.Text) ||
            (x.CustomerCode.PrivateName + " " + x.ExtensionData + "" + x.CustomerCode + " " + x.FinalPrice + " " + x.OrderCode + " " + x.CustomerCode.LastName).StartsWith(txtSearch.Text) ||
            (x.ExtensionData + "" + x.CustomerCode + " " + x.FinalPrice + " " + x.OrderCode + " " + x.CustomerCode.PrivateName + " " + x.CustomerCode.LastName).StartsWith(txtSearch.Text) ||
            (x.FinalPrice + "" + x.ExtensionData + " " + x.CustomerCode + " " + x.OrderCode + " " + x.CustomerCode.PrivateName + " " + x.CustomerCode.LastName).StartsWith(txtSearch.Text) ||
            (x.OrderCode + "" + x.ExtensionData + " " + x.FinalPrice + " " + x.CustomerCode + " " + x.CustomerCode.PrivateName + " " + x.CustomerCode.LastName).StartsWith(txtSearch.Text)).Count().ToString();
        }

        //private void delete_Click(object sender, RoutedEventArgs e)
        //{
        //    MyOrders my = LVSOrder.SelectedItem as MyOrders;
        //    MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך\nלמחוק את ההזמנה מהרשימה", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
        //    if (result == MessageBoxResult.No) return;
        //    bool x = Global.sharat.DeleteOrder(my);
        //    foreach (DetailProduct item in detailProducts)
        //    {
        //        if (item.OrderCode == my)
        //        {
        //            bool a = Global.sharat.DeleteDProduct(item);
        //        }
        //    }
        //    foreach (DetailMeal item2 in detailMeal)
        //    {
        //        if (item2.OrderCode == my)
        //        {
        //            bool a = Global.sharat.DeleteDMeal(item2);
        //        }
        //    }
        //    this.NavigationService.Navigate(new OrderList());
        //}

        private void LVSOrder_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //detailMeal = Global.sharat.GetAllDetailMeals().FirstOrDefault(u => u.OrderCode.OrderCode == (LVSOrder.SelectedItem as MyOrders).OrderCode);
            //f = Global.sharat.GetAllDetailIngredients();/*.Where(x => x.DetailMealCode.DetailMealCode == detailMeal.DetailMealCode).ToList();*/
            //f.Where(x => x.DetailMealCode.DetailMealCode == detailMeal.DetailMealCode).ToList();
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new ShowThisOrder(LVSOrder.SelectedItem as MyOrders, (LVSOrder.SelectedItem as MyOrders).CustomerCode.CustomerId.ToString()));
        }

        private void out_Click(object sender, RoutedEventArgs e)
        {
            NavigationService myFrame = NavigationService.GetNavigationService(this);
            myFrame.Navigate(new PageOK());
        }
    }


    

   
}
