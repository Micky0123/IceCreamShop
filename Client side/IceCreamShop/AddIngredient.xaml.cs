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
    /// Interaction logic for AddIngredient.xaml
    /// </summary>
    public partial class AddIngredient : Page
    {
        int status = 1;
        Ingredient i = null;

        public AddIngredient()
        {
            InitializeComponent();
            save.Content = "שמור";
            i = new Ingredient();
            this.DataContext = i;
            //if (i.Active)
            //    yes.IsChecked = true;
        }

        public AddIngredient(Ingredient ingredientToUp)
        {
            InitializeComponent();
            save.Content = "עדכן";
            this.i = ingredientToUp;
            this.DataContext = i;
            status = 2;
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            if (i.IngredientName == null|| i.TypeIngCode==null)
            {
                message.Text = "שם רכיב וסוג הינם שדות חובה";
            }
            else
            {
                if (UnitsInStock.Text == "0"&& i.Available==true)
                    txtmassege.Visibility = Visibility.Visible;
                else
                {
                    bool x = false;
                    if (status == 1)
                        x = Global.sharat.AddIngredient(i);
                    if (status == 2)
                        x = Global.sharat.UpdateIngredients(i);
                    if (x)
                    {
                      
                            NavigationService nav = NavigationService.GetNavigationService(this);
                            nav.Navigate(new IngredientList());

                    }
                    else
                        message.Text = " ייתכן שהנתונים שהזנת חסרים או שגויים";
                }
            }

        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //this.DataContext = i;
            cmbType.ItemsSource = Global.sharat.GetAllTypeIngredients();
            if (i.TypeIngCode != null)
                cmbType.SelectedItem = cmbType.ItemsSource.Cast<TypeIngredient>().FirstOrDefault(x => x.TypeIngName == i.TypeIngCode.TypeIngName);
        }

        private void check_Checked(object sender, RoutedEventArgs e)
        {
            UnitsInStock.Visibility = Visibility.Visible;
            sum.Visibility = Visibility.Visible;
        }

        private void check_Unchecked(object sender, RoutedEventArgs e)
        {
            UnitsInStock.Visibility = Visibility.Collapsed;
            sum.Visibility = Visibility.Collapsed;
        }
    }
}
