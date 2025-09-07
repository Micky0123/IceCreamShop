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
    /// Interaction logic for CustomerEnter.xaml
    /// </summary>
    public partial class CustomerEnter : Page
    {
        //שלב ראשון - יצירת ליסט מסוג מנה בהזמנה מחוץ לכל הפונקציות עדיין בתוך הקלאס.
        //בלחיצה על פריט מסוים - פונקציה שמוסיפה את הפריט ללליסט
        //הצגה בסטאק את מה שיש בליסט
        //מעבר בפור על כל מה שיש בליסט - 
        //foreach (var item in collection)
        //{ 
        //    StackPanel s = new StackPanel();
        //    Image g = new Image();
        //    TextBox t = new TextBox();
        //    t.Text= item.Name;
        //    s.Children.Add(t);
        //    s.Children.Add(g);


        //sal.Children.Add(s);
        //DetailProduct detailProducts;
        //List<Product> products;
        //List<DetailMeal> detailMeals = new List<DetailMeal>();


        List<Product> productlist = Global.sharat.GetAvilableProducts();
        List<Product> products = new List<Product>();
        List<Meal> meallist = Global.sharat.GetAvilableMeals();
        List<Meal> meals = new List<Meal>();
        List<DetailMeal> lista = new List<DetailMeal>();
        List<DetailProduct> listapro= new List<DetailProduct>();

        public CustomerEnter()
        {
            InitializeComponent();
            price.Content = Global.FinalPrice + " " + "שח";
            txtName.Text = "ל" + Global.CustomerUser.PrivateName + " " + Global.CustomerUser.LastName;
            meals = Global.mealAmount.Where(x => x.Active).OrderBy(x=>x.MealName).ToList();
            products = Global.proAmount.Where(x => x.Active).OrderBy(x=>x.ProductName).ToList();
            List<Product> sauces = Global.myDetailProduct;
            foreach (var item in products)
            {
                gridProduct.Children.Add(new UCProduct(item));
            }
            foreach (var item in meals)
            {
                gridMeal.Children.Add(new UCMeal(item));
            }
            foreach (DetailMeal detailMeal in Global.l)
            {
                stcSal.Children.Add(new UCMealBag(detailMeal, this));
            }
            //listapro = new List<DetailProduct>();
            foreach (DetailProduct detailProduct in Global.lp)
            {
                stcSal.Children.Add(new UCProductSal(detailProduct, this));
            }
        }

        private void payment_Click_1(object sender, RoutedEventArgs e)
        {
            if (Global.FinalPrice > 0)
            {
                NavigationService nav = NavigationService.GetNavigationService(this);
                nav.Navigate(new Pay(Global.CustomerUser, this));
            }
            else
            {
                MessageBoxResult result = MessageBox.Show("סל הקניות שלך רייק\nהאם ברצונך להוסיף מנות", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.Yes, MessageBoxOptions.RtlReading);
                if (result == MessageBoxResult.Yes) return;
                else
                {
                    NavigationService nav = NavigationService.GetNavigationService(this);
                    nav.Navigate(new Password());
                }
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new AddCustomer(Global.CustomerUser,true));
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new OrderList(Global.CustomerUser.CustomerId));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("האם את/ה בטוח/ה שברצונך לבטל הזמנה זו", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
            if (result == MessageBoxResult.No) return;
            else
            {
                foreach (DetailMeal detailMeal in Global.l)
                {
                    stcSal.Children.Add(new UCMealBag(detailMeal, this,"clear"));
                }
                NavigationService nav = NavigationService.GetNavigationService(this);
                nav.Navigate(new Password());
            }
        }
    }
}
