using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class ProductBD : BaseDB
    {
        protected override BaseEntity CreatModel()
        {
            Product entity=new Product();
            entity.Available = Convert.ToBoolean(reader["Available"]);
            entity.ProductName = Convert.ToString(reader["ProductName"]);
            entity.ProductCode = Convert.ToInt32(reader["ProductCode"]);
            entity.Price= Convert.ToDouble(reader["Price"]);
            entity.UnitsInStock = Convert.ToInt32(reader["UnitsInStock"]);
            entity.Active = Convert.ToBoolean(reader["Active"]);
            return entity;
        }

        public List<Product> SelectAll()
        {
            
                Select();
            
            return list.Cast<Product>().ToList();
        }

        public Product GetProductById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.ProductCode == id);
        }

        public List<Product> GetList()
        {
            return list.Cast<Product>().ToList();
        }
        public override bool Add(BaseEntity entity)
        {
            if (entity is Product)
            {
                if (list.Count == 0)
                    (entity as Product).ProductCode = 1;
                else
                    (entity as Product).ProductCode = GetList().Max(x => x.ProductCode) + 1;
                return base.Add(entity);//קריאה לפעולה שמבצעת בפועל את ההוספה במחלקת הבסיס
            }
            return false;
        }

        public override string GetTableName()
        {
            return "Product";
        }

        //protected new List<Product> Select()
        //{
        //    List<Product> list = new List<Product>();
        //    command.Connection = connection;
        //    connection.Open();
        //    reader = command.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        list.Add(CreatModel() as Product);
        //    }
        //    if (reader != null)
        //        reader.Close();
        //    if (connection.State == ConnectionState.Open)
        //        connection.Close();
        //    return list;
        //}
    }
}
