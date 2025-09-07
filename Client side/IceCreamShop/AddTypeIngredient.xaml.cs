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
    /// Interaction logic for AddTypeIngredient.xaml
    /// </summary>
    public partial class AddTypeIngredient : Page
    {
        int status = 1;
        TypeIngredient ti = null;
       
        //DetailTypeIng d = new DetailTypeIng();
        //int a = 0;

        public AddTypeIngredient()
        {
            InitializeComponent();
            ti = new TypeIngredient();
            this.DataContext = ti;
            save.Content = "שמור";
            if (yes.IsChecked != true)
                no.IsChecked = true;
            //a =0 ;
            //d = new DetailTypeIng();
            //this.DataContext = d;
        }

        public AddTypeIngredient(TypeIngredient tiToUp )
        {
            InitializeComponent();
            this.ti = tiToUp;
            save.Content = "עדכן";
            //am.Text = Convert.ToString(Global.sharat.GetAmountOfDetailTypeIngs(ti));
            this.DataContext = ti;
            status = 2;
            if (yes.IsChecked != true)
                no.IsChecked = true;
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {

            if (ti.TypeIngName == null)
            {
                message.Text = "שם רכיב הינו שדה חובה ";
            }
            else
            {
                bool x = false;
                if (status == 1)
                    x = Global.sharat.AddTypeIngredient(ti);
                if (status == 2)
                    x = Global.sharat.UpdateTypeIng(ti);
                if (x)
                {
                    message.Text = "הפרטים נשמרו בהצלחה";
                    NavigationService nav = NavigationService.GetNavigationService(this);
                    nav.Navigate(new TypeIngredientList());

                    //c = customerToUp;
                    this.DataContext = ti;
                }
                else
                    message.Text = "אירעה תקלה במהלך השמירה הנתונים לא נשמרו\n ייתכן שהנתונים שהזנת חסרים או שגויים";
            }

        }
    }
}



