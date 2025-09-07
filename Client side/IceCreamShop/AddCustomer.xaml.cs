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
    /// Interaction logic for AddCustomer.xaml
    /// </summary>
    public partial class AddCustomer : Page
    {
        int status = 1; // 1= Add 2= Update
        Customers c = null;

        public AddCustomer()
        {
            InitializeComponent();
            save.Content = "שמור";
            this.c = new Customers();
            c.CustomerCode = Global.sharat.GetLastCode()+1;
            this.DataContext = c;
            status = 1;


        }
        public AddCustomer(Customers customerToUp)
        {
            InitializeComponent();
            save.Content = "עדכן";
            this.c = customerToUp;
            this.DataContext = c;
            status = 2;
        }
        public AddCustomer(Customers customerToUp,bool x)
        {
            InitializeComponent();
            save.Content = "עדכן";
            this.c = customerToUp;
            this.DataContext = c;
            status = 2;
            if (x)
                @out.Visibility = Visibility.Visible;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //this.DataContext = c;
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {

            if (c.PrivateName == null || c.LastName == null || c.Phone == 0 || c.CustomerId == null)
            {

                message.Text = "שם פרטי ,שם משפחה ת.ז. וטלפון הינם שדות חובה";

            }

            else
            {
                bool x = false;
                if (status == 1)
                {
                    x = Global.sharat.AddCustomer(c);
                }
                if (status == 2)
                {
                    
                        x = Global.sharat.UpdateCustomers(c);
                   
                }
                if (x)
                {

                    if (Global.IsManagerUser)
                    {
                        NavigationService nav = NavigationService.GetNavigationService(this);
                        nav.Navigate(new CustomersList());
                    }
                    else
                    {
                        Global.CustomerUser = c;
                        Global.CustomerUser.CustomerCode = c.CustomerCode;
                        //this.DataContext = c;
                        //x = Global.sharat.UpdateCustomers(Global.CustomerUser);
                        NavigationService nav = NavigationService.GetNavigationService(this);
                        nav.Navigate(new CustomerEnter());

                    }

                }
                else
                    message.Text = "אירעה תקלה במהלך השמירה הנתונים לא נשמרו\n ייתכן שהנתונים שהזנת חסרים או שגויים";
            }
        }
        private void TextBox_KeyUp(object sender, KeyEventArgs e)
        {

            if (Global.IsManagerUser == true)
            {
                Customers c1 = Global.sharat.GetCustomerById(txtId.Text);
                if (c1 != null)//נצמא תלמיד עם התז הזה
                {
                    this.c = c1;
                    this.DataContext = c;
                    status = 2;
                    message.Text = "תעודת הזהות שהקשת זוהתה במערכת ניתן לעדכן פרטים ולשמור";
                }
            }
            else
            {
                //bool x = Global.sharat.IsFoundCustomer(txtId.Text);

                //if (x == true)
                //{
                //    message.Text = "תעודת זהות שהקשת קיימת במערכת אם ברצונך לעדכן פרטים הכנס לחשבונך עם סיסמה";

                //}
            }

        }

        private void out_Click(object sender, RoutedEventArgs e)
        {
            NavigationService myFrame = NavigationService.GetNavigationService(this);
            myFrame.Navigate(new CustomerEnter());
        }

        //private void RadioButton_Checked(object sender, RoutedEventArgs e)
        //{
        //    c.PaymentMethod = "מזומן";
        //}

        //private void RadioButton_Checked_1(object sender, RoutedEventArgs e)
        //{
        //    c.PaymentMethod = "אשראי";
        //}
    }
}

