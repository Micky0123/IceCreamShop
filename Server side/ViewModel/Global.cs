using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public static class Global
    {
        public static List<Product> ProductsList = new List<Product>();
        public static List<Customers> CustomersList = new List<Customers>();
        public static List<Meal> MealList = new List<Meal>();
        public static List<MyOrders> OrderList = new List<MyOrders>();
        public static List<DetailIngredient> DetailIngredientsList = new List<DetailIngredient>();
        public static List<DetailMeal> DetailMealList = new List<DetailMeal>();
        public static List<DetailProduct> DetailProductList = new List<DetailProduct>();
        public static List<DetailTypeIng> DetailTypeIngList = new List<DetailTypeIng>();
        public static List<TypeIngredient> TypeIngredientList = new List<TypeIngredient>();
        public static List<Ingredient> IngredientList = new List<Ingredient>();

    }
}
