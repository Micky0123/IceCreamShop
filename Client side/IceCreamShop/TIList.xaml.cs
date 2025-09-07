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
    /// Interaction logic for TIList.xaml
    /// </summary>
    public partial class TIList : Page
    {
        //List<DetailTypeIng> list = new List<DetailTypeIng>();
        
        //public TIList()
        //{
        //    InitializeComponent();
        //    list = Global.sharat.GetAllDetailTypeIngs().ToList();
        //}

        public TIList(Meal m)
        {
            InitializeComponent();
            LVSDetailTypeIng.ItemsSource = Global.sharat.GetAllDetailTypeIngs().Where(x=>x.MealCode.MealName==m.MealName && x.AmountToChoice>0).ToList();
        }


     
    } 
}
