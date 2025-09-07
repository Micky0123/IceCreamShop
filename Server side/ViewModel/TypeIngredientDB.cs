using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class TypeIngredientDB : BaseDB
    {

        protected override BaseEntity CreatModel()
        {
            TypeIngredient entity = new TypeIngredient();
            entity.TypeIngName = Convert.ToString(reader["TypeIngName"]);
            entity.TypeIngCode = Convert.ToInt32(reader["TypeIngCode"]);
            entity.Active = Convert.ToBoolean(reader["Active"]);
            return entity;
        }

        public List<TypeIngredient> SelectAll()
        {
            Select();

            return list.Cast<TypeIngredient>().ToList();
        }

        public TypeIngredient GetTypeIngredientById(int id)
        {
            return SelectAll().FirstOrDefault(item => item.TypeIngCode == id);
        }

        public List<TypeIngredient> GetList()
        {
            return list.Cast<TypeIngredient>().ToList();
        }
        public override bool Add(BaseEntity entity)
        {
            if (entity is TypeIngredient)
            {
                if (list.Count == 0)
                    (entity as TypeIngredient).TypeIngCode = 1;
                else
                    (entity as TypeIngredient).TypeIngCode = GetList().Max(x => x.TypeIngCode) + 1;
                return base.Add(entity);//קריאה לפעולה שמבצעת בפועל את ההוספה במחלקת הבסיס
            }
            return false;
        }

        public override string GetTableName()
        {
            return "TypeIngredient";
        }
    }
}
