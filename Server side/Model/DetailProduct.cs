using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DetailProduct : BaseEntity
    {
        public MyOrders OrderCode { get; set; }
        public Product ProductCode { get; set; }
        public int Amount { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "OrderCode", "ProductCode" };
        }

        public override string GetTableName()
        {
            return "DetailProduct";
        }
    }
}
