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
    /// Interaction logic for UCIngredient.xaml
    /// </summary>
    public partial class UCIngredient : UserControl
    {
        Ingredient i;
        UCTypeIng hfg;
        TypeIngredient ti;
        int c;
        Meal myParent;
        PageMeal p;
        //static string[] list = new string[Global.sharat.GetAllIngredients().Count];
        DetailIngredient di = new DetailIngredient();
        Button button2 = new Button();
        bool t = false;
        //int[,] t = new int[,];

        public UCIngredient(UCTypeIng j, Ingredient i, int c, Meal meal, TypeIngredient type, PageMeal p)
        {
            InitializeComponent();
            hfg = j;
            this.i = i;
            this.DataContext = i;
            this.c = c;
            this.myParent = meal;
            this.ti = type;
            this.p = p;
            if (i.Available==false || Global.ingAmount.FirstOrDefault(x => x.IngredientCode == i.IngredientCode).UnitsInStock <= 0)
                //if (i.Available==false|| Global.ingAmount.FirstOrDefault(x => x.IngredientCode == i.IngredientCode).UnitsInStock <= 0)
            {
                stock.Visibility = Visibility.Visible;
                ingredient.Background = Brushes.LightYellow;
            }
        }
        //public UCIngredient(UCTypeIng j, Ingredient i, int c, Meal meal, TypeIngredient type, PageMeal p,bool x)
        //{
        //    InitializeComponent();
        //    hfg = j;
        //    this.i = i;
        //    this.DataContext = i;
        //    this.c = c;
        //    this.myParent = meal;
        //    this.ti = type;
        //    this.p = p;
        //    this.t = x;
        //    hfg.ingredients1.Add(i);
        //}

        private void ingredient_Click(object sender, RoutedEventArgs e)
        {
            if (i.Available && Global.ingAmount.FirstOrDefault(x => x.IngredientCode == i.IngredientCode).UnitsInStock > 0)
            {
                p.need.Visibility = Visibility.Collapsed;
                Button button = sender as Button;
                if (t)
                    button.Background = Brushes.DarkRed;
                if (button.Background == Brushes.LightYellow)
                {
                    if (hfg.ingredients1.Count < c)
                    {

                        di.IngredientCode = i;
                        di.DetailMealCode = p.dm;
                        Global.myDetailIngredient.Add(di);


                        hfg.ingredients1.Add(i);
                        button.Background = Brushes.LightPink;
                        p.addToListin(i);
                        Global.ingAmount.FirstOrDefault(x => x.IngredientCode == i.IngredientCode).UnitsInStock -= 1;
                    }
                    else
                    {
                        hfg.textmessenge.Visibility = Visibility.Visible;
                        hfg.textmessenge.Text = "מס הפרטים מוגבל";
                    }
                }
                else
                {
                    Global.ingAmount.FirstOrDefault(x => x.IngredientCode == i.IngredientCode).UnitsInStock += 1;
                    Global.myDetailIngredient.Remove(di);
                    hfg.ingredients1.Remove(i);
                    button.Background = Brushes.LightYellow;
                    if (hfg.ingredients1.Count < c)
                    {
                        hfg.textmessenge.Visibility = Visibility.Collapsed;
                    }
                }
            }
            else
                stock.Visibility = Visibility.Visible;
            //else
            //{
            //    stock.Visibility = Visibility.Visible;
            //}









            //Button button = sender as Button;
            //if (button.Background != Brushes.LightYellow)
            //{
            //    p.aaaa.Remove(i);
            //    hfg.ingredients1.Remove(i);
            //    button.Background = Brushes.LightYellow;
            //    if (hfg.ingredients1.Count < c)
            //    {
            //        hfg.textmessenge.Visibility = Visibility.Collapsed;
            //    }
            //}
            //else
            //{
            //    if (hfg.ingredients1.Count < c)
            //    {
            //        p.aaaa.Add(i);
            //        hfg.ingredients1.Add(i);
            //        button.Background = Brushes.LightPink;

            //    }
            //    else
            //    {
            //        hfg.textmessenge.Visibility = Visibility.Visible;
            //        hfg.textmessenge.Text = "מס הפרטים מוגבל";
            //    }
            //}

        }

        //private void ingredient_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        //{
        //    //this.ingredient.Background = new SolidColorBrush(Colors .White);
        //}

        //public void ChangeColor(Color color)
        //{
        //    ingredient.Background = new SolidColorBrush(color);
        //}

    }
}
//    Global.iAndT.Add(this.ti, this.i);
//this.ingredient.Background = new SolidColorBrush(Colors.LightPink);
//for (int x = 1; x < list.Length; x++)
//{
//    if (this.i.IngredientName == list[x])
//    {
//        this.ingredient.Background = new SolidColorBrush(Colors.LightYellow);
//        for (int r = 1; r < list.Length; r++)
//        {
//            if(list[r]==null)
//            {
//                list[x] = i.IngredientName;
//                break;
//            }
//        }
//    }
//    else
//    {
//        this.ingredient.Background = new SolidColorBrush(Colors.LightPink);

//    }
//}



//this.ingredient.Background = new SolidColorBrush(Colors.LightPink);
//list.Add(i.IngredientName);
//this.ingredient.Background = new SolidColorBrush(Colors.LightPink);
//if (this.ingredient.Background == SolidColorBrush.)
//{

//}



//new CustomerEnter(i.IngredientName);

//if (Global.AmountGlobali <= Global.AmountTo)
//{
//    this.ingredient.Background = new SolidColorBrush(Colors.LightPink);
//    Global.AmountGlobali++;
//}

//if(a<=c)
//if (w==true)
//{
//if(clic==false)
// {
//     this.ingredient.Background = new SolidColorBrush(Colors.LightPink);
//     clic = true;
// }
//else
// {
//     this.ingredient.Background = new SolidColorBrush(Colors.LightYellow);
//     clic = false;
// }
//    a++;
//}
