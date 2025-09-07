using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class MyOrdersDB : BaseDB
    {
      
        protected override BaseEntity CreatModel()
        {
            MyOrders entity = new MyOrders();
            entity.OrderCode = Convert.ToInt32(reader["OrderCode"]);
            entity.CustomerCode = MyDB.customersDB.GetCustomersById(Convert.ToInt32( reader["CustomerCode"]));
            entity.DateAndTime = Convert.ToDateTime(reader["DateAndTime"]);
            entity.FinalPrice = Convert.ToInt32(reader["FinalPrice"]);
            entity.PaymentMethod = Convert.ToString(reader["PaymentMethod"]);
            return entity;
        }


        public List<MyOrders> SelectAll()
        {
            
                Select();
            
            return list.Cast<MyOrders>().ToList();
        }

        public MyOrders GetOrderById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.OrderCode == id);
        }

        public List<MyOrders> GetList()
        {
            return list.Cast<MyOrders>().ToList();
        }

        public override bool Add(BaseEntity entity)
        {
            if (entity is MyOrders)
            {
                if (list.Count == 0)
                    (entity as MyOrders).OrderCode = 1;
                else
                    (entity as MyOrders).OrderCode = GetList().Max(x => x.OrderCode) + 1;

                return base.Add(entity);//קריאה לפעולה שמבצעת בפועל את ההוספה במחלקת הבסיס
            }
            return false;
        }

        public override string GetTableName()
        {
            return "MyOrders";
        }

        //protected new List<Order> Select()
        //{
        //    List<Order> list = new List<Order>();
        //    command.Connection = connection;
        //    connection.Open();
        //    reader = command.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        list.Add(CreatModel() as Order);
        //    }
        //    if (reader != null)
        //        reader.Close();
        //    if (connection.State == ConnectionState.Open)
        //        connection.Close();
        //    return list;
        //}
    }
}
