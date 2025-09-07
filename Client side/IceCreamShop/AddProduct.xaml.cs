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
    /// Interaction logic for AddProduct.xaml
    /// </summary>
    public partial class AddProduct : Page
    {
        int status = 1;
        Product p = null;
       
        public AddProduct()
        {
            InitializeComponent();
            save.Content = "שמור";
            p = new Product();
            this.DataContext = p;
            //if (check.IsChecked == true)
            //    UnitsInStock.Visibility = Visibility.Visible;
        }

        public AddProduct(Product productToUp)
        {
            InitializeComponent();
            save.Content = "עדכן";
            this.p = productToUp;
            this.DataContext = p;
           
            status = 2;
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            if (p.ProductName == null || p.Price == 0)
            {
                message.Text = "שם מוצר ומחיר הינם שדות חובה ";
            }
            else
            {
                if (UnitsInStock.Text == "0" && p.Available == true)
                    txtmassege.Visibility = Visibility.Visible;
                else
                {
                    bool x = false;
                    if (status == 1)
                        x = Global.sharat.AddProduct(p);
                    if (status == 2)
                        x = Global.sharat.UpdateProducts(p);
                    if (x)
                    {
                        //    message.Text = "הפרטים נשמרו בהצלחה";
                        //    this.DataContext = p;
                        NavigationService nav = NavigationService.GetNavigationService(this);
                        nav.Navigate(new ProductList());

                        //c = customerToUp;

                    }
                    else
                        message.Text = "אירעה תקלה במהלך השמירה הנתונים לא נשמרו\n ייתכן שהנתונים שהזנת חסרים או שגויים";
                }
            }
        
        }

    
        private void check_Checked(object sender, RoutedEventArgs e)
        {
            UnitsInStock.Visibility = Visibility.Visible;
            sum2.Visibility = Visibility.Visible;
        }

        private void check_Unchecked(object sender, RoutedEventArgs e)
        {
            UnitsInStock.Visibility = Visibility.Collapsed;
            sum2.Visibility = Visibility.Collapsed;
        }
    }
}
