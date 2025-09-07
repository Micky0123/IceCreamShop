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
    /// Interaction logic for UCMeal.xaml
    /// </summary>
    public partial class UCMeal : UserControl
    {
        //List<Meal> meals = new List<Meal>;
        Meal m;
        List < DetailMeal> detailMeals=new List<DetailMeal>();
        public UCMeal(Meal m)
        {
            InitializeComponent();
            this.m = m;
            this.DataContext = m;
            im.Source = MyImage.GetImage(m.Picture2);
            if (!m.Available)
                stock.Visibility = Visibility.Visible;


        }
        //public UCMeal(MyOrders o)
        //{
        //    InitializeComponent();
        //    this.detailMeals = Global.sharat.DetailMealToOrder(o);

        //    //meals = Global.sharat.GetMealByOrder(o,);
        //}

        private void שם_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new PageMeal(m));
        }

      
    }
}
