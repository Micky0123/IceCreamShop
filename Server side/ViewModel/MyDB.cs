using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public static class MyDB
    {
        public static CustomersDB customersDB = new CustomersDB();
        public static MealDB mealDB = new MealDB();
        public static ProductBD productBD = new ProductBD();
        public static TypeIngredientDB typeIngredientDB = new TypeIngredientDB();
        public static IngredientDB ingredientDB = new IngredientDB();
        public static DetailTypeIngDB detailTypeIngDB = new DetailTypeIngDB();
        public static MyOrdersDB MyOrdersDB = new MyOrdersDB();
        public static DetailMealDB detailMealDB = new DetailMealDB();
        public static DetailIngredientDB detailIngredientDB = new DetailIngredientDB();
        public static DetailProductDB detailProductDB = new DetailProductDB();

    }
}
