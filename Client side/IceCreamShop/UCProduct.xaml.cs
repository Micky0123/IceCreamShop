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
    /// Interaction logic for UCSal.xaml
    /// </summary>
    public partial class UCProduct : UserControl
    {
        Product p;
        Product p2;
        public UCProduct(Product p2)
        {
            InitializeComponent();
            this.p2 =p2;
            this.p = Global.proAmount.FirstOrDefault(x => x.ProductCode == p2.ProductCode);
            this.DataContext = p;
            pr.Content = p.ProductName + " " + p.Price + "שח";
            if (p.Available == false || p.UnitsInStock <= 0)
            {
                stock.Visibility = Visibility.Visible;
            }
        }

        private void שם_Click(object sender, RoutedEventArgs e)
        {
            if (p.Available==true || p.UnitsInStock < 0)
            {
                if (stock.Visibility == Visibility.Collapsed)
                {
                    Button button = sender as Button;
                    if (pr.Background == Brushes.LightYellow)
                    {
                        pr.Background = Brushes.LightPink;
                        Global.products.Add(p);
                        DetailProduct dp = new DetailProduct();
                        dp.ProductCode = p;
                        dp.Amount = 1;
                        Global.lp.Add(dp);
                        Global.FinalPrice += p.Price;
                        p.UnitsInStock -= 1;
                        Global.proAmount.FirstOrDefault(x => x.ProductCode == p2.ProductCode).UnitsInStock -= 1;
                        //bool x = Global.sharat.UpdateProducts(p);
                        //if (x)
                        //{
                            NavigationService nav = NavigationService.GetNavigationService(this);
                            nav.Navigate(new CustomerEnter());
                        //}
                    }
                }
            }
        }
    }

}
