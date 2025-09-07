using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DetailMeal : BaseEntity
    {
        public int DetailMealCode { get; set; } 
        public MyOrders OrderCode { get; set; }
         public Meal MealCode { get; set; }
        public int Amount { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "DetailMealCode" };
        }

        public override string GetTableName()
        {
            return "DetailMeal";
        }
    }
}
