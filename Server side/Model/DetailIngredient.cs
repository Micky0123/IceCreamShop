using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DetailIngredient : BaseEntity
    {
       public Ingredient IngredientCode { get; set; }
       public DetailMeal DetailMealCode { get; set; }
       public override string[] GetKeyFields()
       {
            return new string[] { "IngredientCode", "DetailMealCode" };
       }

       public override string GetTableName()
       {
            return "DetailIngredient";
       }
    }
}
