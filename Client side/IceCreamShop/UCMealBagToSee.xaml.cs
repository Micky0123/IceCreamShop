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
    public partial class UCMealBagToSee : UserControl
    {
        List<DetailMeal> listS = new List<DetailMeal>();
        DetailMeal dim;
        CustomerDetail myParent;
        public string t;
        List<TypeIngredient> typeIngredients;
        Meal meal;
        int a;//כמות לבחירה
        List<DetailIngredient> details;//פרטי הרכיבים הקשורים למנה זו

        public UCMealBagToSee(DetailMeal dm, CustomerDetail myParent)
        {
            InitializeComponent();
            this.dim = dm;
            this.DataContext = dm;
            meal = dm.MealCode;
            typeIngredients = Global.sharat.GetTypeIngredientByMeal(dm.DetailMealCode);


            //foreach (DetailIngredient item in Global.myDetailIngredient)
            //{
            //    if (item.DetailMealCode == dim)
            //    {
            //        t += (item.IngredientCode.IngredientName + "-");
            //        foreach (TypeIngredient item2 in typeIngredients)
            //        {
            //            if (item.IngredientCode.TypeIngCode == item2)
            //            {

            //                t += (item2.TypeIngName);
            //            }
            //        }

            //    }
            //}
            t += dim.MealCode.MealName + " " + "רכיבים:" + " ";
            foreach (DetailIngredient item3 in Global.myDetailIngredient)
            {
                if (item3.DetailMealCode == dim)
                {
                    t += (item3.IngredientCode.IngredientName + ",");
                }
            }
            t += dim.MealCode.Price + " " + "שח";
            //foreach (Ingredient item in Global.ingredients1)
            //{
            //    t += (item.IngredientName + " ");
            //}
            txtdetails.Text = t;
            image1.Source = MyImage.GetImage(meal.Picture2);
            this.myParent = myParent;
            btnDeleteMeal.Visibility = Visibility.Visible;
            txtamount.Content = dim.Amount;
            a = dim.Amount;
            details = Global.myDetailIngredient.Where(x => x.DetailMealCode.DetailMealCode == dim.DetailMealCode).ToList();
        }
        private void btnDeleteMeal_Click(object sender, RoutedEventArgs e)
        {

            if (wrp.Visibility == Visibility.Visible)
            {
                listS.Add(dim);
                wrp.Visibility = Visibility.Collapsed;
            }
            foreach (DetailMeal item in listS)
            {

                Global.l.Remove(item);
                Global.FinalPrice -= item.MealCode.Price * item.Amount;
            }
            foreach (var item in details)
            {
                Global.myDetailIngredient.Remove(item);
                Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode.IngredientCode).UnitsInStock += 1;
            }
            myParent.price.Content = Global.FinalPrice + " " + "שח";
            Global.mealAmount.FirstOrDefault(q => q.MealCode == meal.MealCode).UnitsInStock += a;

        }

        private void פלוס_Click(object sender, RoutedEventArgs e)
        {
            bool z = false;
            //הוספה
            if (Global.mealAmount.FirstOrDefault(q => q.MealCode == meal.MealCode).UnitsInStock >= 1)
            {
                foreach (var item in details)
                {
                    if (Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode.IngredientCode).UnitsInStock <= 0)
                        z = true;
                }
                if (z == false)
                {
                    a++;
                    txtamount.Content = a;
                    Global.FinalPrice += dim.MealCode.Price;
                    myParent.price.Content = Global.FinalPrice + " " + "שח";
                    dim.Amount = a;
                    Global.mealAmount.FirstOrDefault(q => q.MealCode == meal.MealCode).UnitsInStock -= 1;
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
                txtamount.Content = a;
                Global.FinalPrice -= dim.MealCode.Price;
                myParent.price.Content = Global.FinalPrice + " " + "שח";
                dim.Amount = a;
                Global.mealAmount.FirstOrDefault(q => q.MealCode == meal.MealCode).UnitsInStock += 1;
                foreach (var item in details)
                {
                    Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode.IngredientCode).UnitsInStock += 1;
                }
            }

        }
    }
}
