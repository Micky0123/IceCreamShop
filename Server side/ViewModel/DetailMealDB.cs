using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class DetailMealDB : BaseDB
    {
       
        protected override BaseEntity CreatModel()
        {
            DetailMeal entity = new DetailMeal();
            entity.DetailMealCode = Convert.ToInt32(reader["DetailMealCode"]);
            entity.OrderCode = MyDB.MyOrdersDB.GetOrderById(Convert.ToInt32(reader["OrderCode"]));
            //int i=
            entity.MealCode =MyDB.mealDB.GetMealById( Convert.ToInt32(reader["MealCode"]));
            entity.Amount = Convert.ToInt32(reader["Amount"]);
            return entity;
        }

        public List<DetailMeal> SelectAll()
        {

            Select();

            return list.Cast<DetailMeal>().ToList();
        }

        public List<DetailMeal> GetList()
        {
            return list.Cast<DetailMeal>().ToList();
        }


        public DetailMeal GetDetailMealById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.MealCode.MealCode == id);
        }


        public override string GetTableName()
        {
            return "DetailMeal";
        }

        public override bool Add(BaseEntity entity)
        {
            if (entity is DetailMeal)
            {
                if (list.Count == 0)
                    (entity as DetailMeal).DetailMealCode = 1;
                else
                    (entity as DetailMeal).DetailMealCode = GetList().Max(x => x.DetailMealCode) + 1;
                return base.Add(entity);//קריאה לפעולה שמבצעת בפועל את ההוספה במחלקת הבסיס
            }
            return false;
        }
        //protected new List<DetailMeal> Select()
        //{
        //    List<DetailMeal> list = new List<DetailMeal>();
        //    command.Connection = connection;
        //    connection.Open();
        //    reader = command.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        list.Add(CreatModel() as DetailMeal);
        //    }
        //    if (reader != null)
        //        reader.Close();
        //    if (connection.State == ConnectionState.Open)
        //        connection.Close();
        //    return list;
        //}
    }
}
