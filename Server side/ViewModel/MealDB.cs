using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class MealDB : BaseDB
    {
        protected override BaseEntity CreatModel()
        {
            Meal entity = new Meal();
            entity.MealCode = Convert.ToInt32(reader["MealCode"]);
            entity.MealName = Convert.ToString(reader["MealName"]);
            entity.Price = Convert.ToDouble(reader["Price"]);
            entity.Available = Convert.ToBoolean(reader["Available"]);
            entity.MyText = Convert.ToString(reader["MyText"]);
            entity.Picture2 = Convert.ToString(reader["Picture2"]);
            entity.UnitsInStock = Convert.ToInt32(reader["UnitsInStock"]);
            entity.Active = Convert.ToBoolean(reader["Active"]);
            return entity;
        }


        public List<Meal> SelectAll()
        {
            Select();
                return list.Cast<Meal>().ToList();
        }

        public Meal GetMealById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.MealCode == id);
        }

        public List<Meal> GetList()
        {
            return list.Cast<Meal>().ToList();
        }

        public override bool Add(BaseEntity entity)
        {
            if (entity is Meal)
            {
                if (list.Count == 0)
                    (entity as Meal).MealCode = 1;
                else
                    (entity as Meal).MealCode = GetList().Max(x => x.MealCode) + 1;
                return base.Add(entity);//קריאה לפעולה שמבצעת בפועל את ההוספה במחלקת הבסיס
            }
            return false;
        }
        public bool Add(Meal m, Dictionary<int,int> detailtype)
        {
            try
            {
                if (list.Count == 0)
                    m.MealCode = 1;
                else
                    m.MealCode = GetList().Max(x => x.MealCode) + 1;
                Open();
                command.CommandText = SQLBuilder.InsertSQL(m);//הוספת סוג הרכיב
                Write();
                foreach (var item in detailtype)//הוספת כל סוגי הרכיבים לטבלת קשר
                {
                    DetailTypeIng ltt = new DetailTypeIng();
                    ltt.MealCode = m;
                    ltt.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById(item.Key);
                    ltt.AmountToChoice = item.Value;
                    command.CommandText = SQLBuilder.InsertSQL(ltt);
                    Write();
                    Read();
                }
               Read();
                //MyDB.detailTypeIngDB.Read();
                //MyDB.mealDB.Read();
                Close();
                return true;
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open)
                    Close();
                System.Diagnostics.Debug.WriteLine(ex.Message + "\nSQL:" + command.CommandText);
                return false;
            }
        }
        public bool Update(Meal t, Dictionary<int, int> detailtype)
        {
            try
            {
                Open();
                command.CommandText = SQLBuilder.UpdateSQL(t);
                Write();
                foreach (var item in detailtype)
                {
                    //בדיקה האם סוג הרכיב הזה עדיין לא כתוב עבור המנה הזו
                    if (MyDB.detailTypeIngDB.GetList().FirstOrDefault(x => x.MealCode.MealCode == t.MealCode && x.TypeIngCode.TypeIngCode == item.Key) == null)
                    {
                        DetailTypeIng ltt = new DetailTypeIng();
                        ltt.MealCode = t;
                        ltt.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById(item.Key);
                        ltt.AmountToChoice = item.Value;
                        command.CommandText = SQLBuilder.InsertSQL(ltt);
                        //MyDB.detailTypeIngDB.Update(ltt);
                        Write(); 
                    }
                    MyDB.detailTypeIngDB.Read();

                }
                Read();
                //MyDB.mealDB.Read();
                //MyDB.detailTypeIngDB.Read();
                Close();
                return true;
            }
            catch (Exception ex)
            {
                if (connection.State == ConnectionState.Open)
                    Close();
                System.Diagnostics.Debug.WriteLine(ex.Message + "\nSQL:" + command.CommandText);
                return false;
            }
        }

        public override string GetTableName()
        {
            return "Meal";
        }

    }
}
