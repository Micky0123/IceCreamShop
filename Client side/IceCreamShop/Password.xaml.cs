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


namespace IceCreamShop
{
    /// <summary>
    /// Interaction logic for Password.xaml
    /// </summary>
    public partial class Password : Page
    {
        public Password()
        {
            InitializeComponent();
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Global.FinalPrice = 0;
            Global.products.Clear();
            Global.l.Clear();
            Global.lp.Clear();
           Global.proAmount =Global.sharat.GetActivProducts();//רשימת מוצרים לעדכון מלאי
      Global.mealAmount =Global.sharat.GetActivMeals();//רשימת מנות לעדכון מלאי
    Global.ingAmount =Global.sharat.GetActivIngredients();//רשימת רכיבים לעדכון מלאי
    }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(pass.Password))
            {
                // הצג תיבת הודעה המבקשת מהמשתמש להזין סיסמה
                //MessageBox.Show("אנא הזן סיסמה");
                txtError.Visibility = Visibility.Visible;
            }
            else
            {
                //מסתירה את הודעת השגיאה
                txtError.Visibility = Visibility.Collapsed;
                Global.CustomerUser = Global.sharat.GetCustomerById(Convert.ToString(pass.Password));
            }
            if (Global.CustomerUser != null)
            {
                pass.Password = "";
                Global.mealAmount = Global.sharat.GetActivMeals();
                Global.ingAmount = Global.sharat.GetActivIngredients();
                //דפדוף לתפריט כניסת לקוח
                NavigationService nav = NavigationService.GetNavigationService(this);
                nav.Navigate(new CustomerEnter());
            }

            else
            {
                //ifשליחה לשרת שיבדוק האם זו סיסמת מנהל
                if (pass.Password == Global.pass)
                {
                    pass.Password = "";
                    Global.IsManagerUser = true;
                    NavigationService nav = NavigationService.GetNavigationService(this);
                    nav.Navigate(new Window2());
                }
                else
                {
                    txtError.Visibility = Visibility.Visible;
                }
            }


            ////מסתירה את הודעת השגיאה
            //txtError.Visibility = Visibility.Collapsed;
            //if(pass.Password==Global.pass)
            //{
            //    Global.IsManagerUser = true;
            //    NavigationService nav = NavigationService.GetNavigationService(this);
            //    nav.Navigate(new Window2());
            //}

            //else
            //{
            //    bool x = Global.sharat.IsFoundCustomer(pass.Password);
            //    if(x)
            //    {
            //        Global.CustomerUser = Global.sharat.GetCustomerById(pass.Password);
            //        //דפדוף לתפריט כניסת לקוח
            //        NavigationService nav = NavigationService.GetNavigationService(this);
            //        nav.Navigate(new CustomerEnter());
            //    }
            //    else
            //        txtError.Visibility = Visibility.Visible;
            //}




            //מסתירה את הודעת השגיאה
            //txtError.Visibility = Visibility.Collapsed;
            //Global.CustomerUser = Global.sharat.GetCustomerById(pass.Password);
            //if (Global.CustomerUser != null)
            //{

            //    //txtId.Text = "";
            //    pass.Password = "";
            //    Global.IsManagerUser = false;
            //    //דפדוף לתפריט כניסת לקוח
               
            //    NavigationService nav = NavigationService.GetNavigationService(this);
            //    nav.Navigate(new CustomerEnter());

            //}
            //else
            //{

            //    //ifשליחה לשרת שיבדוק האם זו סיסמת מנהל
            //    if (pass.Password == Global.pass)
            //    {
            //        //txtId.Text = "";
            //        pass.Password = "";
            //        Global.IsManagerUser = true;
            //        NavigationService nav = NavigationService.GetNavigationService(this);
            //        nav.Navigate(new Window2());
            //    }
            //    else
            //    {
                   
            //        txtError.Visibility = Visibility.Collapsed;
            //    }
            //}
        }

        private void btnAddCustomer_Click(object sender, RoutedEventArgs e)
        {
            Global.IsManagerUser = false;
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new AddCustomer());

        }

        private void pass_KeyDown(object sender, KeyEventArgs e)
        {
            txtError.Visibility = Visibility.Collapsed;
            if (pass.Password == Global.pass)
            {
                //txtId.Text = "";
                pass.Password = "";
                Global.IsManagerUser = true;
                NavigationService nav = NavigationService.GetNavigationService(this);
                nav.Navigate(new Window2());
            }
            else
            {
                //txtError.Visibility = Visibility.Collapsed;
                Global.CustomerUser = Global.sharat.GetCustomerById(pass.Password);
                if (Global.CustomerUser != null)
                {
                    Global.l.Clear();
                    Global.lp.Clear();
                    // דפדוף לתפריט כניסת לקוח
                    NavigationService nav = NavigationService.GetNavigationService(this);
                    nav.Navigate(new CustomerEnter());

                }
                else
                    txtError.Visibility = Visibility.Collapsed;
                    txtError.Text = "הסיסמא שגויה";
            }
        }

      
    }
}

