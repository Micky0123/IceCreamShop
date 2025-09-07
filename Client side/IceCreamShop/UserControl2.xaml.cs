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
    /// Interaction logic for UserControl2.xaml
    /// </summary>
    public partial class UserControl2 : UserControl
    {
        AddMeal myParent;
        TypeIngredient t;
        //List<DetailTypeIng> detailTypeIng=new List<DetailTypeIng>();
        DetailTypeIng detailTypeIng;
        int c = 0;
        bool b;//האם חובה

        public UserControl2()
        {
            InitializeComponent();
        }

        public UserControl2(AddMeal myParent, TypeIngredient ti, Meal meal)
        {
            InitializeComponent();
            this.detailTypeIng = Global.sharat.GetAllDetailTypeIngs().Where(x=>x.TypeIngCode.Active==true).FirstOrDefault(x => x.MealCode.MealName == meal.MealName && x.TypeIngCode.TypeIngCode == ti.TypeIngCode);
            this.myParent = myParent;
            this.t = ti;
            this.DataContext = t;
            keep.Content = 0;
            //myParent.

        }
        public UserControl2(AddMeal myParent, TypeIngredient ti, bool b, Meal meal)
        {
            InitializeComponent();
            this.myParent = myParent;
            this.detailTypeIng = Global.sharat.GetAllDetailTypeIngs().FirstOrDefault(x => x.MealCode.MealName == meal.MealName && x.TypeIngCode.TypeIngCode == ti.TypeIngCode);
            this.t = ti;
            this.DataContext = t;
            keep.Content = Global.sharat.GetAmountOfDetailTypeIngs(ti, meal).ToString();
            this.c = Convert.ToInt32(Global.sharat.GetAmountOfDetailTypeIngs(ti, meal).ToString());
            if (detailTypeIng.NeedThis == true)
            {
                yes.IsChecked = true;
            }
            else
                no.IsChecked = true;
        }
        private void מינוס_Click(object sender, RoutedEventArgs e)
        {
            //הפחתה
            if (c > 0)
            {
                c--;
                keep.Content = c;
                if (Global.typeIngDic.TryGetValue(t.TypeIngCode, out int value))
                {
                    Global.typeIngDic[t.TypeIngCode]--;
                }
                else
                {
                    Global.typeIngDic.Add(t.TypeIngCode, c);
                }
            }
        }
        private void פלוס_Click(object sender, RoutedEventArgs e)
        {
            //הוספה
            c++;
            keep.Content = c;
            //אם יש כבר מספר מוסיף 1 יותר
            if (Global.typeIngDic.TryGetValue(t.TypeIngCode, out int value))
            {
                Global.typeIngDic[t.TypeIngCode]++;
            }
            //אם לא מוסיף חדש
            else
            {
                Global.typeIngDic.Add(t.TypeIngCode, c);
            }
        }

        private void yes_Checked(object sender, RoutedEventArgs e)
        {
            //Global.needDic.Add(t.TypeIngCode, true);
            b = true;
            myParent.Need(true);
            
            if (Global.needDic.TryGetValue(t.TypeIngCode, out bool value))
            {
                Global.needDic[t.TypeIngCode] = true;
            }
            //אם לא מוסיף חדש
            else
            {
                Global.needDic.Add(t.TypeIngCode, true);
            }
        }

        private void yes_Unchecked(object sender, RoutedEventArgs e)
        {
            b = false;
            myParent.Need(false);
        }

        private void no_Checked(object sender, RoutedEventArgs e)
        {
            b = false;
            myParent.Need(false);
            if (Global.needDic.TryGetValue(t.TypeIngCode, out bool value))
            {
                Global.needDic[t.TypeIngCode]=false;
            }
            //אם לא מוסיף חדש
            else
            {
                Global.needDic.Add(t.TypeIngCode, false);
            }
         
        }
    }

}
//foreach (var item in Global.typeIngDic)
//{//עוברת על כל העצמים ובודקת אם קיים
//    if (item.Key == t.TypeIngCode)
//    {
//        int value = item.Value + 1;

//    }
//    else
//        Global.typeIngDic.Add(t.TypeIngCode, c);

//}



//foreach (var item in Global.typeIngDic)
//{//עוברת על כל העצמים ובודקת אם קיים
//    if (item.Key == t.TypeIngCode)
//    {
//        int value = item.Value + 1;

//    }
//    else
//        Global.typeIngDic.Add(t.TypeIngCode, c);

//}


//private void amount_TextChanged(object sender, TextChangedEventArgs e)
//{
//    if (amount.Text == "")
//    {
//        //
//    }
//    else
//    {
//        Global.typeIngDic.Add(t.TypeIngCode, int.Parse(amount.Text));
//    }

//}

//private void amount_TextInput(object sender, TextCompositionEventArgs e)
//{
//    Global.typeIngDic.Add(t.TypeIngCode, int.Parse(amount.Text));
//}
