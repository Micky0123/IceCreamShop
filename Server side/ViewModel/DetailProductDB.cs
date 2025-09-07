using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class DetailProductDB : BaseDB
    {
     
        protected override BaseEntity CreatModel()
        {
            DetailProduct entity = new DetailProduct();
            entity.OrderCode =MyDB.MyOrdersDB.GetOrderById(Convert.ToInt32(reader["OrderCode"]));
            entity.ProductCode = MyDB.productBD.GetProductById(Convert.ToInt32(reader["ProductCode"]));
            entity.Amount = Convert.ToInt32(reader["Amount"]);
            return entity;
        }

        public List<DetailProduct> SelectAll()
        {
            return list.Cast<DetailProduct>().ToList();
        }

        public List<DetailProduct> GetList()
        {
            return list.Cast<DetailProduct>().ToList();
        }

        public DetailProduct GetDetailProductById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.ProductCode.ProductCode == id);
        }

        public override string GetTableName()
        {
            return "DetailProduct";
        }

        //protected new List<DetailProduct> Select()
        //{
        //    List<DetailProduct> list = new List<DetailProduct>();
        //    command.Connection = connection;
        //    connection.Open();
        //    reader = command.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        list.Add(CreatModel() as DetailProduct);
        //    }
        //    if (reader != null)
        //        reader.Close();
        //    if (connection.State == ConnectionState.Open)
        //        connection.Close();
        //    return list;
        //}
    }
}
