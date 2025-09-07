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
    /// Interaction logic for UCShowMeal.xaml
    /// </summary>
    public partial class UCShowMeal : UserControl
    {
        Meal m;
    
        public UCShowMeal()
        {
            InitializeComponent();
            this.m = m;
            this.DataContext = m;
            im.Source = MyImage.GetImage(m.Picture2);
        }


    }
}
