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
    /// Interaction logic for UCTypeIng.xaml
    /// </summary>
    public partial class UCTypeIng : UserControl
    {
        public List<Ingredient> ingredients1 = new List<Ingredient>();
        public List<Ingredient> ingredients12 = new List<Ingredient>();
        DetailTypeIng ti;
        PageMeal p;
        Meal myParent;
        public UCTypeIng(PageMeal p, DetailTypeIng ti, Meal myParent)
        {
            InitializeComponent();
            //ingredients1 = new List<Ingredient>();
            this.ti = ti;
            this.DataContext = ti;
            this.p = p;
            this.myParent = myParent;
            List<Ingredient> ingredients = Global.ingAmount.Where(x => x.Active&& x.TypeIngCode.TypeIngCode==ti.TypeIngCode.TypeIngCode).ToList();
            if (ti.NeedThis)
                txtneed.Visibility = Visibility.Visible;
            //Dictionary<int, int> di;
            //di.Values = Global.sharat.GetIngOfTypeIng(ti);
            foreach (var item in ingredients)
            {
                gridIngName.Children.Add(new UCIngredient(this, item, ti.AmountToChoice, myParent, ti.TypeIngCode, p));
            }
            p.Abc(ingredients1);
        }
        //public UCTypeIng(PageMeal p, DetailTypeIng ti, Meal myParent, List<Ingredient> ing)
        //{
        //    InitializeComponent();
        //    //ingredients1 = new List<Ingredient>();
        //    this.ti = ti;
        //    this.DataContext = ti;
        //    this.p = p;
        //    this.myParent = myParent;
        //    List<Ingredient> lastIng = ing;//רשימת הרכיבים שנבחרו
        //    List<Ingredient> ingredients = Global.sharat.GetIngOfTypeIng(ti).Where(x => x.Active).ToList();
        //    if (ti.NeedThis)
        //        txtneed.Visibility = Visibility.Visible;
        //    //foreach (var item in ingredients)
        //    //{
        //    //   if(ing.Contains(item)==false)
        //    //        gridIngName.Children.Add(new UCIngredient(this, item, ti.AmountToChoice, myParent, ti.TypeIngCode, p, true));
        //    //   else
        //    //        gridIngName.Children.Add(new UCIngredient(this, item, ti.AmountToChoice, myParent, ti.TypeIngCode, p));
        //    //}

        //    foreach (var item in ingredients)
        //    {
        //      foreach(Ingredient item2 in ing)
        //        {
        //            if(item==item2)
        //                gridIngName.Children.Add(new UCIngredient(this, item, ti.AmountToChoice, myParent, ti.TypeIngCode, p, true));
        //            else
        //                gridIngName.Children.Add(new UCIngredient(this, item, ti.AmountToChoice, myParent, ti.TypeIngCode, p));
        //        }
        //    }
        //    //this.ingredients12 = ing;
        //    //    foreach(var item2 in ingredients12)
        //    //    {
        //    //        if(item2==item)
        //    //        {
        //    //            ingredients12.Remove(item2);
        //    //        }
        //    //        else
        //    //            gridIngName.Children.Add(new UCIngredient(this, item, ti.AmountToChoice, myParent, ti.TypeIngCode, p));
        //    //    }
        //    p.Abc(ingredients1);//
        //}

        //public UCTypeIng()
        //{

        //}


    }
}