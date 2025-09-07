using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
namespace ViewModel
{
   public static class SQLBuilder
   {

        public static string InsertSQL(BaseEntity entity)
        {
            Type type = entity.GetType();
            string command = "Insert Into " + entity.GetTableName() + " (";
            string values = " Values (";
            foreach (var item in type.GetProperties())
            {
                if (item.CanWrite)
                {
                    object value = item.GetValue(entity);
                    command += item.Name + " ,";
                    values += PutValue(value) + " , ";
                }
            }
            command = command.Substring(0, command.Length - 2) + ")";
            values = values.Substring(0, values.Length - 2) + ")";
            return command + values;
        }

        public static string UpdateSQL(BaseEntity entity)
        {
            Type type = entity.GetType();
            string command = "Update " + entity.GetTableName() + " set ";
            foreach (var item in type.GetProperties())
            {
                if (item.CanWrite)
                {
                    object value = item.GetValue(entity);
                    command += item.Name + " = " + PutValue(value) + ", ";
                }
            }
            string where = "";
            foreach (var item in entity.GetKeyFields())
            {
                if (where != "")
                    where += " And ";
                object value = entity.GetType().GetProperty(item).GetValue(entity);
                where += item + " = " + PutValue(value);
            }
            command = command.Substring(0, command.Length - 2) + " Where " + where;
            return command;
        }


        public static string DeleteSQL(BaseEntity entity)
        {
            Type type = entity.GetType();
            string command = "Delete From " + entity.GetTableName() + " Where ";
            string where = "";
            foreach (var item in entity.GetKeyFields())
            {
                if (where != "")
                    where += " And ";
                var value = entity.GetType().GetProperty(item).GetValue(entity);
                where += item + " = " + PutValue(value);
            }
            command += where;
            return command;
        }



        //מקבלת ערך של מאפיין וממירה אותו לערך שצריך להיות במשפט SQL
        private static string PutValue(object value)
        {
            if (value == null)
                return "' '";
            if (value is BaseEntity)//אם הוא מסוג אובייקט צריך לשלוף ממנו את הקוד
            {
                BaseEntity entity1 = value as BaseEntity;
                string k = entity1.GetKeyFields()[0];
                value = value.GetType().GetProperty(k).GetValue(value);
            }

            if (value is string || value is DateTime)
                return "'" + value + "'";
            return value.ToString();
        }


    }
}
