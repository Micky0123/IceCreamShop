using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IceCreamShop.ServiceReference1;


namespace IceCreamShop
{
    public class Global
    {
        public static string pass = "1234";
        //מיצרים עצם מסוג השרת
        public static Service1Client sharat = new Service1Client();
        //שומרת את הלקוח הנוכחי
        public static Customers CustomerUser;
        //האם יש כרגע מנהל
        public static bool IsManagerUser;
        public static List<Product> myDetailProduct { get; set; }//רשימת פרטי מוצר בהזמנה
        public static List<DetailProduct> lp = new List<DetailProduct>();//רשימת פרטי המוצרים
        public static List<DetailMeal> l = new List<DetailMeal>();//רשימת פרטי המנות
        public static List<Ingredient> ingredients1=new List<Ingredient>();//רשימת כל הרכיבים
        public static List<Product> products = new List<Product>();//רשימת מוצרים
        public static List<DetailIngredient> myDetailIngredient = new List<DetailIngredient>();//רשימת קישור הרכיבים להזמנת מנה
        public static Dictionary<int, int> typeIngDic = new Dictionary<int, int>();//קישור רכיבים למנה
        public static Dictionary<int, bool> needDic = new Dictionary<int, bool>();//קישור רכיבים למנה
        public static double FinalPrice=0;//מחיר סופי

        public static List<Product> proAmount;/* = sharat.GetActivProducts();*///רשימת מוצרים לעדכון מלאי
        public static List<Meal> mealAmount; /*= sharat.GetActivMeals()*///רשימת מנות לעדכון מלאי
        public static List<Ingredient> ingAmount;/* = sharat.GetActivIngredients();*///רשימת רכיבים לעדכון מלאי

        public static string GetCurrentPath()
        {
            //מחזירה את מיקום קובץ ההרצה של הפרויקט
            string path = System.IO.Directory.GetCurrentDirectory();
            //מייצרים ממנו מחרוזת חדשה ללא 2 התיקיות האחרונות
            string[] arr = path.Split('\\');
            path = "";
            for (int i = 0; i < arr.Length - 2; i++)
            {
                path += arr[i] + "\\";
            }
            return path;//קיבלנו את המיקום של תיקיית הפרויקט
        }
       
    }
}

