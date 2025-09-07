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
    /// Interaction logic for UCThisMeal.xaml
    /// </summary>
    public partial class UCThisMeal : UserControl
    {
        List<DetailIngredient> ingredients;
        DetailMeal detailMeal1;
        List<string> ingredientNames = new List<string>();

        public UCThisMeal(DetailMeal detailMeal, int x, List<DetailIngredient> details)
        {
            InitializeComponent();
            this.detailMeal1 = detailMeal;
            this.DataContext = detailMeal1;
            ingredients = details;
            //this.ingredients = Global.sharat.GetAllDetailIngredients().Where(e => e.DetailMealCode.DetailMealCode == detailMeal1.DetailMealCode).ToList();//כאן יש בעיה
            if (x == 1)
            {
                a.Visibility = Visibility.Visible;
                image.Source = MyImage.GetImage(detailMeal1.MealCode.Picture2);
                foreach (var item in ingredients)
                {
                    if (item.DetailMealCode.MealCode.MealCode == detailMeal.MealCode.MealCode)
                    {
                        f.Text += "," + item.IngredientCode.IngredientName;
                        //foreach (var item2 in ingredientNames)
                        //{
                        //    if (item.IngredientCode.IngredientName == item2)
                        //    {
                        //        ingredientNames.Add(item.IngredientCode.IngredientName);
                        //    }

                        //}
                    }
                }

               
                //foreach (DetailIngredient item3 in ingredients)
                //{
                //        f.Text += (","+ item3.IngredientCode.IngredientName);
                //}
                //foreach (DetailIngredient detailIngredient in ingredients)
                //{
                //    ing.Text = detailIngredient.IngredientCode.IngredientName;
                //}
            }
            else
            {
                if (x == 2)
                {
                    b.Visibility = Visibility.Visible;
                    price.Text = (detailMeal1.MealCode.Price * detailMeal1.Amount).ToString();
                }
                else
                {
                    c.Visibility = Visibility.Visible;
                    sum.Text = (detailMeal1.Amount).ToString();
                }
            }

        }
    }
}

