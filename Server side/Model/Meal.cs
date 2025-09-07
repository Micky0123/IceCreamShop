using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Meal : BaseEntity
    {
        public int MealCode { get; set; }
        public string MealName { get; set; }
        public double Price { get; set; }
        public bool Available { get; set; }
        public string MyText { get; set; }
        public string Picture2 { get; set; }
        public int UnitsInStock { get; set; }
        public bool Active { get; set; }

        public override string[] GetKeyFields()
    {
        return new string[] { "MealCode" };
    }

    public override string GetTableName()
    {
        return "Meal";
    }
}
}
