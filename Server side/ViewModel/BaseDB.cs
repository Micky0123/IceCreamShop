using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using Model;
using System.Data;

namespace ViewModel
{
    public abstract class BaseDB
    {
        private string connectionString;
        protected OleDbConnection connection;
        protected OleDbDataReader reader;
        protected OleDbCommand command;
        protected List<BaseEntity> list = new List<BaseEntity>();//שומרת את נתוני הטבלה כאובייקטים ברשימה
        protected abstract BaseEntity CreatModel();
        public abstract string GetTableName();
        public BaseDB()
        {
            connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + GetCurrentPath() + "Data\\IceCream_Project.mdb";
            connection = new OleDbConnection(connectionString);
            command = new OleDbCommand();
            Select();
        }

        protected void Open()//פותחת קישור
        {
            command.Connection = connection;
            if (connection.State != ConnectionState.Open)
                connection.Open();
        }
        protected void Close()//סוגרת קישור
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
        }
        internal void Read()//קוראת נתונים מטבלה מסוימת ומכניסה לרשימה
        {
            list.Clear();
            //פועלת בהנחה שהקישור אכן פתוח
            command.CommandText = "select * from " + GetTableName();
            reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(CreatModel());
            }
            if (reader != null)
                reader.Close();
        }
        protected void Select()//מבצעת את כל השליפה
        {
            Open();
            Read();
            Close();
        }
        public static string GetCurrentPath()
        {
            string path = System.IO.Directory.GetCurrentDirectory();  //מחזיר את הנתיב של התקיה שבו נמצא קובץ ההרצה של הפרויקט
            string[] arr = path.Split('\\'); //מפריד לחלקים
            path = "";
            for (int i = 0; i < arr.Length - 3; i++) //מחבר הכל שוב חוץ ה-3 חלקים האחרונים
            {
                path += arr[i] + "\\";
            }
            return path;
        }


        protected void Write()//כותבת לאקסס לפי הפקודה שיש לה
        {
            command.ExecuteNonQuery();//הפעלת הפקודה
        }
        private bool SaveEntity()
        {
            try
            {
                Open();
                Write();
                Read();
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
        public virtual bool Add(BaseEntity entity)//מבצעת הוספה של פריט זה לאקסס
        {
            command.CommandText = SQLBuilder.InsertSQL(entity);
            return SaveEntity();
        }

        public bool Update(BaseEntity entity)//מבצעת עדכון של פריט זה באקסס
        {
            command.CommandText = SQLBuilder.UpdateSQL(entity);
            return SaveEntity();
        }
        public bool Delete(BaseEntity entity)//מבצעת מחיקה של פריט זה באקסס
        {
            command.CommandText = SQLBuilder.DeleteSQL(entity);
            return SaveEntity();
        }
        public virtual bool AddList(List<BaseEntity> entities)//מבצעת הוספה של פריטים לאקסס
        {
            int x = 0;
            Open();
            foreach (var item in entities)
            {
                command.CommandText = SQLBuilder.InsertSQL(item);
                x += command.ExecuteNonQuery();//הפעלת הפקודה
            }

            if (x > 0)//אם השינוי התבצע
            {
                Read();//קורא מחדש את הטבלה
                Close();
                return true;
            }
            else
            {
                Close();
                return false;
            }
        }
    }
}
