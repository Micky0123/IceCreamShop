using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class DetailIngredientDB : BaseDB
    {
       
        protected override BaseEntity CreatModel()
        {
            DetailIngredient entity=new DetailIngredient();
            int id = (int)reader["IngredientCode"];
            entity.IngredientCode =MyDB.ingredientDB.SelectAll().FirstOrDefault(x=>x.IngredientCode==id);
            int id2 = (int)reader["DetailMealCode"];
            entity.DetailMealCode = MyDB.detailMealDB.SelectAll().FirstOrDefault(x => x.DetailMealCode == id2);
            return entity;
        }

        public List<DetailIngredient> SelectAll()
        {

            Select();
            return list.Cast<DetailIngredient>().ToList();
        }

        public DetailIngredient GetDetailIngredientById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.IngredientCode.IngredientCode == id);
        }

        public override string GetTableName()
        {
            return "DetailIngredient";
        }

        

        //protected new List<DetailIngredient> Select()
        //{
        //    List<DetailIngredient> list = new List<DetailIngredient>();
        //    command.Connection = connection;
        //    connection.Open();
        //    reader = command.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        list.Add(CreatModel() as DetailIngredient);
        //    }
        //    if (reader != null)
        //        reader.Close();
        //    if (connection.State == ConnectionState.Open)
        //        connection.Close();
        //    return list;
        //}
    }
}
