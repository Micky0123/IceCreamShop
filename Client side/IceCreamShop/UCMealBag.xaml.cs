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
    /// Interaction logic for UCMealBag.xaml
    /// </summary>
    public partial class UCMealBag : UserControl
    {
        List<DetailMeal> listS = new List<DetailMeal>();//יצירת רשימה חדשה בשביל המחיקה
        DetailMeal dim;//פרטי מנה זו
        CustomerEnter myParent;//דף קודם
        public string t;//כיתוב
        List<TypeIngredient> typeIngredients;//סוגי רכיבים למנה זו
        Meal meal;//מנה זו
        int a;//כמות לבחירה
        List<DetailIngredient> details;//פרטי הרכיבים הקשורים למנה זו


        public UCMealBag(DetailMeal dm, CustomerEnter myParent)
        {
            InitializeComponent();
            this.dim = dm;
            this.DataContext = dm;
            meal = dm.MealCode;
            typeIngredients = Global.sharat.GetTypeIngredientByMeal(dm.DetailMealCode);
            t += dim.MealCode.MealName + " " + "רכיבים:" + " ";

            foreach (DetailIngredient item3 in Global.myDetailIngredient)
            {
                if (item3.DetailMealCode == dim)
                {
                    t += (item3.IngredientCode.IngredientName + ",");
                }
            }
            t += dim.MealCode.Price + " " + "שח";
            txtdetails.Text = t;
            image1.Source = MyImage.GetImage(meal.Picture2);
            this.myParent = myParent;
            //cbExtra.IsChecked = true;
            btnDeleteMeal.Visibility = Visibility.Visible;
            txtamount.Content = dim.Amount;
            a = dim.Amount;

            stock.Visibility = Visibility.Collapsed;
           details = Global.myDetailIngredient.Where(x => x.DetailMealCode.DetailMealCode==dim.DetailMealCode).ToList();
        }

        public UCMealBag(DetailMeal dm, CustomerEnter myParent, string s)
        {
            //מחיקת המנות בביטול הזמנה
            InitializeComponent();
            this.dim = dm;
            this.DataContext = dm;
            meal = dm.MealCode;
            typeIngredients = Global.sharat.GetTypeIngredientByMeal(dm.DetailMealCode);
            t += dim.MealCode.MealName + " " /*"רכיבים:"+" "*/;
            foreach (DetailIngredient item3 in Global.myDetailIngredient)
            {
                if (item3.DetailMealCode == dim)
                {
                    t += (item3.IngredientCode.IngredientName + ",");
                }
            }
            txtdetails.Text = t;
            image1.Source = MyImage.GetImage(meal.Picture2);
            this.myParent = myParent;
            //cbExtra.IsChecked = true;
            btnDeleteMeal.Visibility = Visibility.Visible;
            txtamount.Content = dim.Amount;
            a = dim.Amount;
            if (s == "clear")
            {
                meal.UnitsInStock += a;
                Global.mealAmount.FirstOrDefault(x => x.MealCode == meal.MealCode).UnitsInStock += a;
                //bool x = Global.sharat.UpdateUnitsInStockInMeal(meal);
            }
            details = Global.myDetailIngredient.Where(x => x.DetailMealCode.DetailMealCode == dim.DetailMealCode).ToList();
        }
        //private void cbExtra_Click(object sender, RoutedEventArgs e)
        //{

        //}

        private void btnDeleteMeal_Click(object sender, RoutedEventArgs e)
        {
            //מחיקת מנה זו
            if (wrp.Visibility == Visibility.Visible)
            {
              
                listS.Add(dim);
                wrp.Visibility = Visibility.Collapsed;
            }
            for (int i = 0; i < a; i++)
            {
                foreach (DetailMeal item in listS)
                {
                    Global.l.Remove(item);
                    Global.FinalPrice -= item.MealCode.Price;
                }
                //meal.UnitsInStock += a;
                foreach (var item in details)
                {
                   Global.myDetailIngredient.Remove(item);
                   Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode.IngredientCode).UnitsInStock += 1;
                }

                //bool x = Global.sharat.UpdateUnitsInStockInMeal(meal);
                //if (x)
                myParent.price.Content = Global.FinalPrice + " " + "שח";

            }
            Global.mealAmount.FirstOrDefault(q => q.MealCode == meal.MealCode).UnitsInStock += a;
        }

        private void פלוס_Click(object sender, RoutedEventArgs e)
        {
            bool z = false;
            //הוספה
            if (Global.mealAmount.FirstOrDefault(q => q.MealCode == meal.MealCode).UnitsInStock> 0)
            {
                foreach (var item in details)
                {
                    if (Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode.IngredientCode).UnitsInStock <= 0)
                        z = true;
                }
                if (z == false)
                {
                    a++;
                    //meal.UnitsInStock -= 1;
                    Global.mealAmount.FirstOrDefault(q => q.MealCode == meal.MealCode).UnitsInStock -= 1;
                    //bool x = Global.sharat.UpdateUnitsInStockInMeal(meal);
                    txtamount.Content = a;
                    Global.FinalPrice += dim.MealCode.Price;
                    myParent.price.Content = Global.FinalPrice + " " + "שח";
                    dim.Amount = a;
                    foreach (var item in details)
                    {
                        Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode.IngredientCode).UnitsInStock -= 1;
                    }
                }
                else
                    stocki.Visibility = Visibility.Visible;
            }
            else
                stock.Visibility = Visibility.Visible;
        }

        private void מינוס_Click(object sender, RoutedEventArgs e)
        {
            stocki.Visibility = Visibility.Collapsed;
            //הפחתה
            if (a > 1)
            {
                stock.Visibility = Visibility.Collapsed;
                a--;
                //meal.UnitsInStock += 1;
                Global.mealAmount.FirstOrDefault(q => q.MealCode == meal.MealCode).UnitsInStock += 1;
                //bool x = Global.sharat.UpdateUnitsInStockInMeal(meal);
                txtamount.Content = a;
                Global.FinalPrice -= dim.MealCode.Price;
                myParent.price.Content = Global.FinalPrice + " " + "שח";
                dim.Amount = a;
                foreach (var item in details)
                {
                    Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode.IngredientCode).UnitsInStock += 1;
                }
            }
        }

        //private void edit_Click(object sender, RoutedEventArgs e)
        //{
        //    //עריכת מנה זו
        //    List<Ingredient> ingredients = new List<Ingredient>();//רשימת רכיבים של מנה זו שנבחרו כבר
        //    foreach (DetailIngredient item3 in Global.myDetailIngredient)
        //    {
        //        if (item3.DetailMealCode == dim)
        //        {
        //            ingredients.Add(item3.IngredientCode);
        //        }
        //    }
        //    NavigationService nav = NavigationService.GetNavigationService(this);
        //    nav.Navigate(new PageMeal(meal, ingredients, a));
        //}
    }
}
