using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class IngredientDB : BaseDB
    {
       

        protected override BaseEntity CreatModel()
        {
            Ingredient entity = new Ingredient();
            entity.IngredientCode= Convert.ToInt32(reader["IngredientCode"]);
            entity.TypeIngCode= MyDB.typeIngredientDB.GetTypeIngredientById(Convert.ToInt32(reader["TypeIngCode"]));
            entity.IngredientName = Convert.ToString(reader["IngredientName"]);
            entity.Available = Convert.ToBoolean(reader["Available"]);
            entity.UnitsInStock = Convert.ToInt32(reader["UnitsInStock"]);
            entity.Active = Convert.ToBoolean(reader["Active"]);
            return entity;
        }

        public List<Ingredient> SelectAll()
        {
            
                Select();
            
            return list.Cast<Ingredient>().ToList();
        }

        public Ingredient GetIngredientById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.IngredientCode == id);
        }

        public List<Ingredient> GetList()
        {
            return list.Cast<Ingredient>().ToList();
        }
        public override bool Add(BaseEntity entity)
        {
            if (entity is Ingredient)
            {
                if (list.Count == 0)
                    (entity as Ingredient).IngredientCode = 1;
                else
                    (entity as Ingredient).IngredientCode = GetList().Max(x => x.IngredientCode) + 1;
                return base.Add(entity);//קריאה לפעולה שמבצעת בפועל את ההוספה במחלקת הבסיס
            }
            return false;
        }

        public override string GetTableName()
        {
            return "Ingredient";
        }

        //protected new List<Ingredient> Select()
        //{
        //    List<Ingredient> list = new List<Ingredient>();
        //    command.Connection = connection;
        //    connection.Open();
        //    reader = command.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        list.Add(CreatModel() as Ingredient);
        //    }
        //    if (reader != null)
        //        reader.Close();
        //    if (connection.State == ConnectionState.Open)
        //        connection.Close();
        //    return list;
        //}
    }
 }

