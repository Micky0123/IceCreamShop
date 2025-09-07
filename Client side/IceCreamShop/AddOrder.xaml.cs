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
    /// Interaction logic for AddOrder.xaml
    /// </summary>
    public partial class AddOrder : Page
    {
        
        List<Product> products2 = new List<Product>();
        List<Ingredient> ingredients2 = new List<Ingredient>();
        List<Meal> meals2 = new List<Meal>();
        public AddOrder()
        {
            InitializeComponent();
            List<Product> products = Global.sharat.GetAllProducts();
            List<Ingredient> ingredients = Global.sharat.GetAllIngredients();
            List<Meal> meals = Global.sharat.GetAllMeals();
            foreach (Product item in products)
            {
                if (item.UnitsInStock <= 5)
                {
                    products2.Add(item);
                    pro.Text += item.ProductName + "\n";
                }
            }
            foreach (Ingredient item in ingredients)
            {
                if (item.UnitsInStock <= 5)
                {
                    ingredients2.Add(item);
                    ing.Text += item.IngredientName + "\n";
                }
            }
            foreach (Meal item in meals)
            {
                if (item.UnitsInStock <= 5)
                {
                    meals2.Add(item);
                    me.Text += item.MealName + "\n";
                }
            }

        }
    }
}
