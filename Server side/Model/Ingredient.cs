using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Ingredient : BaseEntity
    {
        public int IngredientCode { get; set; }
        public string IngredientName { get; set; }
        public TypeIngredient TypeIngCode { get; set; }
        public bool Available { get; set; }
        public int UnitsInStock { get; set; }
        public bool Active { get; set; }



        public override string[] GetKeyFields()
        {
           return new string[] { "IngredientCode" };
        }

        public override string GetTableName()
        {
            return "Ingredient";
        }
    }
}
