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
    /// Interaction logic for Amount.xaml
    /// </summary>
    public partial class Amount : Page
    {
        public Amount()
        {
            InitializeComponent();
        }
        public Amount(TypeIngredient typeIngredient)
        {
            InitializeComponent();
            //if (LVSAmount.ItemsSource != null)
            //{
            //    LVSAmount.ItemsSource = Global.sharat.DetailTypeIngToTypeIng(typeIngredient);
            //}
            LVSAmount.ItemsSource = Global.sharat.DetailTypeIngToTypeIng(typeIngredient).Where(x=>x.AmountToChoice>0 && x.MealCode.Active==true).ToList();

        }

    }

}
