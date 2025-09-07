using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TypeIngredient : BaseEntity
    {
        public int TypeIngCode { get; set; }
        public string TypeIngName { get; set; }
        public bool Active { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "TypeIngCode" };
        }

        public override string GetTableName()
        {
            return "TypeIngredient";
        }
    }

}
