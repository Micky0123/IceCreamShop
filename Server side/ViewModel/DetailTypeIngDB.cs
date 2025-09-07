using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class DetailTypeIngDB : BaseDB
    {

        protected override BaseEntity CreatModel()
        {
            DetailTypeIng entity = new DetailTypeIng();
            entity.MealCode = MyDB.mealDB.GetMealById((int)reader["MealCode"]);
            entity.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById((int)reader["TypeIngCode"]);
            entity.AmountToChoice = Convert.ToInt32(reader["AmountToChoice"]);
            entity.NeedThis = Convert.ToBoolean(reader["NeedThis"]);
            return entity;

        }
      

        public List<DetailTypeIng> SelectAll()
        {
        
                Select();
            
            return list.Cast<DetailTypeIng>().ToList();
        }
        public List<DetailTypeIng> GetList()
        {
            return list.Cast<DetailTypeIng>().ToList();
        }
        public DetailTypeIng GetDetailTypeIngById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.TypeIngCode.TypeIngCode == id);
        }

        public override string GetTableName()
        {
            return "DetailTypeIng";
        }

        //public bool Update(DetailTypeIng detailType)
        //{
        //    try
        //    {
        //        Open();
        //        command.CommandText = SQLBuilder.UpdateSQL(detailType);
        //        Write();
        //        //foreach (var item in detailtype)
        //        //{
        //        //    //בדיקה האם סוג הרכיב הזה עדיין לא כתוב עבור המנה הזו
        //        //    if (MyDB.detailTypeIngDB.GetList().FirstOrDefault(x => x.MealCode.MealCode == t.MealCode && x.TypeIngCode.TypeIngCode == item.Key) == null)
        //        //    {
        //        //        DetailTypeIng ltt = new DetailTypeIng();
        //        //        ltt.MealCode = t;
        //        //        ltt.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById(item.Key);
        //        //        ltt.AmountToChoice = item.Value;
        //        //        command.CommandText = SQLBuilder.InsertSQL(ltt);
        //        //        MyDB.detailTypeIngDB.Update(ltt);

        //        //        Write();
        //        //    }
        //        //}
        //        Read();
        //        MyDB.detailTypeIngDB.Read();
        //        Close();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (connection.State == ConnectionState.Open)
        //            Close();
        //        System.Diagnostics.Debug.WriteLine(ex.Message + "\nSQL:" + command.CommandText);
        //        return false;
        //    }
        //}

        //protected new List<DetailTypeIng> Select()
        //{
        //    List<DetailTypeIng> list = new List<DetailTypeIng>();
        //    command.Connection = connection;
        //    connection.Open();
        //    reader = command.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        list.Add(CreatModel() as DetailTypeIng);
        //    }
        //    if (reader != null)
        //        reader.Close();
        //    if (connection.State == ConnectionState.Open)
        //        connection.Close();
        //    return list;
        //}
    }
}
