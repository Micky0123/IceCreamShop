using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class MyOrders: BaseEntity
    {
        public int OrderCode { get; set; }
        public Customers CustomerCode { get; set; }
        public DateTime DateAndTime { get; set; }
        public double FinalPrice { get; set; }
        public string PaymentMethod { get; set; }


        public override string[] GetKeyFields()
        {
            return new string[] { "OrderCode" };
        }

        public override string GetTableName()
        {
            return "MyOrders";
        }
    }
}
