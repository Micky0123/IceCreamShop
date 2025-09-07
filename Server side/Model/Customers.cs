using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Customers : BaseEntity
    {
        public int CustomerCode { get; set; }
        public string PrivateName { get; set; }
        public string LastName { get; set; }
        public int Phone { get; set; }
        public string CustomerId { get; set; }
        public bool Active { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "CustomerCode" };
        }

        public override string GetTableName()
        {
            return "Customer";
        }

    }
    
}
