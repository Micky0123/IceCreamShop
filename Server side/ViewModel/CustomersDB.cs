using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class CustomersDB : BaseDB
    {

        protected override BaseEntity CreatModel()
        {
            Customers entity = new Customers();
            entity.CustomerCode = Convert.ToInt32(reader["CustomerCode"]);
            entity.PrivateName = Convert.ToString(reader["PrivateName"]);
            entity.LastName = Convert.ToString(reader["LastName"]);
            entity.Phone = Convert.ToInt32(reader["Phone"]);
            entity.CustomerId = Convert.ToString(reader["CustomerId"]);
            entity.Active = Convert.ToBoolean(reader["Active"]);
            return entity;
        }


        public List<Customers> SelectAll()
        {
            Select();
            return list.Cast<Customers>().ToList();
        }
        public List<Customers> GetList()
        {
            return list.Cast<Customers>().ToList();
        }
        public Customers GetCustomersById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.CustomerCode == id);
        }

        public override bool Add(BaseEntity entity)
        {
            //if (entity is Customers)
            //{
            //    var temp = SelectAll().FirstOrDefault(y => y.CustomerCode == (entity as Customers).CustomerCode);
            //    if (temp != null)
            //        return false;
            //}
            //return base.Add(entity);//קריאה לפעולה שמבצעת בפועל את ההוספה במחלקת הבסיס
            if (entity is Customers)
            {
                if (list.Count == 0)
                    (entity as Customers).CustomerCode = 1;
                else
                    (entity as Customers).CustomerCode = GetList().Max(x => x.CustomerCode) + 1;
                return base.Add(entity);//קריאה לפעולה שמבצעת בפועל את ההוספה במחלקת הבסיס

            }
            return false;

        }
        public override string GetTableName()
        {
            return "Customer";
        }

        //protected new List<Customers> Select()
        //{
        //    List<Customers> list = new List<Customers>();
        //    command.Connection = connection;
        //    connection.Open();
        //    reader = command.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        list.Add(CreatModel()as Customers);
        //    }
        //    if (reader != null)
        //        reader.Close();
        //    if (connection.State == ConnectionState.Open)
        //        connection.Close();
        //    return list;
        //}
    }
}
