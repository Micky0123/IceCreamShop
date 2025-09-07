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
    /// Interaction logic for ShowThisOrder.xaml
    /// </summary>
    public partial class ShowThisOrder : Page
    {
        Customers customers = new Customers();
        MyOrders myOrders = new MyOrders();
        List<DetailMeal> detailMeals = new List<DetailMeal>();
        List<DetailProduct> detailProducts = new List<DetailProduct>();
        List<DetailIngredient> dtig2 = new List<DetailIngredient>();


        public ShowThisOrder(string id, List<DetailIngredient> dtig)
        {
            InitializeComponent();
            this.customers = Global.sharat.GetCustomerById(id);
            myOrders = Global.sharat.GetOrderByCodeCustomer(id);//מקבל את ההזמנה האחרונה
            customerd.Text = "שלום ל" + customers.PrivateName + " " + customers.LastName + " " + "מספר ת.ז" + " " + customers.CustomerId + " \n" + "הזמנה מספר" + " " + myOrders.OrderCode+ " "
                + "בוצעה בתאריך" + " " + myOrders.DateAndTime;
            print1.Visibility = Visibility.Visible;
            this.dtig2 = dtig;
            viewDetails(id, myOrders);
            @out.Visibility = Visibility.Visible;
        }
        public ShowThisOrder(MyOrders orders,string id)
        {
            InitializeComponent();
            customerd.Text = "פרוט הזמנה מספר" + " :"+ " "+orders.OrderCode;
            myOrders = orders;
            this.dtig2 = Global.sharat.GetDetailIngredients().Where(x=>x.DetailMealCode.OrderCode.OrderCode==myOrders.OrderCode).ToList();
            viewDetails(id, myOrders);
        }

        public void viewDetails(string id,MyOrders myOrders)
        { 
            
            this.detailMeals = Global.sharat.DetailMealToTypeOrder(myOrders);

            foreach (var item in detailMeals)
            {
                stcPrice.Children.Add(new UCThisMeal(item, 2, dtig2));
                stcName.Children.Add(new UCThisMeal(item, 1, dtig2));
                stcSum.Children.Add(new UCThisMeal(item, 3, dtig2));
            }

            this.detailProducts = Global.sharat.DetailProductToOrder(myOrders);
            foreach (var item2 in detailProducts)
            {
                stcPrice.Children.Add(new UCThisProducct(item2, 2));
                stcName.Children.Add(new UCThisProducct(item2, 1));
                stcSum.Children.Add(new UCThisProducct(item2, 3));
            }
        }

        private void print_Click(object sender, RoutedEventArgs e)
        {
            if(customers != null)
            {
                print1.Visibility = Visibility.Visible;
                print.Visibility = Visibility.Collapsed;
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(print1, "Printing Page");
                }
            }
        }

        private void out_Click(object sender, RoutedEventArgs e)
        {
            NavigationService myFrame = NavigationService.GetNavigationService(this);
            myFrame.Navigate(new PageOK());
        }

        private void out2_Click(object sender, RoutedEventArgs e)
        {
            NavigationService myFrame = NavigationService.GetNavigationService(this);
            myFrame.Navigate(new CustomerEnter());
        }
    }
}

