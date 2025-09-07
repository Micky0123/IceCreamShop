using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DetailTypeIng : BaseEntity
    {
        public Meal MealCode { get; set; }
        public TypeIngredient TypeIngCode { get; set; }
        public int AmountToChoice { get; set; }
        public bool NeedThis { get; set; }

        //public int GetAmountToChoice1()
        //{
        //    return AmountToChoice;
        //}
        public override string[] GetKeyFields()
        {
            return new string[] { "MealCode", "TypeIngCode" };
        }

        public override string GetTableName()
        {
            return "DetailTypeIng";
        }
    }
}
