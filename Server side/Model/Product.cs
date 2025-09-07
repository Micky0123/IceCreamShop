using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Product : BaseEntity
    {
        public int ProductCode { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public bool Available { get; set; }
        public int UnitsInStock { get; set; }
        public bool Active { get; set; }


        public override string[] GetKeyFields()
        {
            return new string[] { "ProductCode" };
        }

        public override string GetTableName()
        {
            return "Product";
        }
    }
}
