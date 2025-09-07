using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using Model;
using ViewModel;


namespace Server
{
    public class Service1 : IService1
    {
        //החזרה
        public List<Product> GetAllProducts()
        {
            return MyDB.productBD.SelectAll();
        }
        public List<Product> GetAvilableProducts()
        {
            return MyDB.productBD.GetList().OrderByDescending(x => x.ProductName).Where(x => x.Available == true).ToList();
        }
        public List<Customers> GetAllCustomers()
        {
            return MyDB.customersDB.GetList().OrderBy(x => x.PrivateName).ToList();
        }
        public List<Meal> GetAllMeals()
        {
            var r = MyDB.mealDB.GetList().OrderBy(x => x.MealCode).ToList();
            return r;
        }
        public List<Meal> GetAvilableMeals()
        {
            return MyDB.mealDB.GetList().OrderBy(x => x.MealCode).Where(x => x.Available == true).ToList();
        }
        public List<MyOrders> GetAllOrder()
        {
            return MyDB.MyOrdersDB.SelectAll();
        }
        public List<Ingredient> GetAllIngredients()
        {
            return MyDB.ingredientDB.GetList().OrderBy(x => x.TypeIngCode.TypeIngName).ToList();
        }
        public List<DetailIngredient> GetAllDetailIngredients()
        {
            return MyDB.detailIngredientDB.SelectAll();
        }
        public List<DetailIngredient> GetDetailIngredients()
        {
            return MyDB.detailIngredientDB.SelectAll();
        }
        public List<DetailMeal> GetAllDetailMeals()
        {
            return MyDB.detailMealDB.SelectAll();
        }
        public List<DetailProduct> GetAllDetailProduct()
        {
            return MyDB.detailProductDB.SelectAll();
        }
        public List<DetailTypeIng> GetAllDetailTypeIngs()
        {
            return MyDB.detailTypeIngDB.SelectAll();
        }
        public List<TypeIngredient> GetAllTypeIngredients()
        {
            return MyDB.typeIngredientDB.SelectAll();
        }
        public List<TypeIngredient> GetTypeIngredientByMeal(int MealCode)
        {
            return MyDB.detailTypeIngDB.GetList().Where(x => x.MealCode.MealCode == MealCode).Select(x => x.TypeIngCode).ToList();
        }
        public List<TypeIngredient> GetTypeIngs()
        {
            return MyDB.typeIngredientDB.SelectAll();
        }
        public List<DetailTypeIng> GetDetailTypeIngs()
        {
            return MyDB.detailTypeIngDB.SelectAll();
        }
        public List<Meal> GetMeal()
        {
            return MyDB.mealDB.SelectAll();
        }
        public int GetPriceToMeal(Meal m)
        {
            int z = Convert.ToInt32(m.Price);
            return z;
        }
        public int GetAmountOfDetailTypeIngs(TypeIngredient t, Meal meal)
        {
            DetailTypeIng detailTypeIng = MyDB.detailTypeIngDB.GetList().FirstOrDefault(x => x.TypeIngCode.TypeIngCode == t.TypeIngCode && x.MealCode.MealCode == meal.MealCode);
            int v = detailTypeIng.AmountToChoice;
            return v;
        }
        public int GetDetailTypeIngs1()
        {
            DetailTypeIng d = new DetailTypeIng();
            int v = d.AmountToChoice;
            return v;
        }
        public List<Ingredient> GetIngOfTypeIng(DetailTypeIng dt)
        {
            return MyDB.ingredientDB.GetList().Where(x => x.TypeIngCode.TypeIngCode == dt.TypeIngCode.TypeIngCode && dt.AmountToChoice > 0).ToList();
        }

        public List<TypeIngredient> GetTypeIngredients()
        {
            return MyDB.typeIngredientDB.GetList().Where(x => x.Active = true).ToList();
        }
        public Customers GetCustomerById(string password)
        {
            return MyDB.customersDB.GetList().FirstOrDefault(x => x.CustomerId == password);
        }

        public List<Customers> GetCustomersByOrder()
        {
            var a = GetAllCustomers();
            return a.OrderBy(x => x.PrivateName).ToList();
        }
        public List<Meal> TypeIngToMeal(TypeIngredient ti)
        {
            return MyDB.detailTypeIngDB.GetList().Where(x => x.TypeIngCode.TypeIngCode == ti.TypeIngCode).Select(x => x.MealCode).ToList();
        }
        public List<Product> GetActivProducts()
        {
            return MyDB.productBD.GetList().Where(x => x.Active = true).ToList();
        }
        public List<Meal> GetActivMeals()
        {
            return MyDB.mealDB.GetList().Where(x => x.Active = true).ToList();
        }
        public List<Ingredient> GetActivIngredients()
        {
            return MyDB.ingredientDB.GetList().OrderBy(x => x.TypeIngCode.TypeIngName).Where(x => x.Active = true).ToList();
        }
        public List<TypeIngredient> GetActivTypeIngs()
        {
            return MyDB.typeIngredientDB.GetList().Where(x => x.Active = true).ToList();
        }



        //הוספה
        public bool AddCustomer(Customers c)
        {
            return MyDB.customersDB.Add(c);
        }
        public bool AddProduct(Product p)
        {
            return MyDB.productBD.Add(p);
        }
        public bool AddMeal(Meal M, Dictionary<int, int> dic)
        {
            return MyDB.mealDB.Add(M, dic);
        }
        public bool AddMeal2(Meal M, Dictionary<int, int> dic, bool a)
        {
            bool x = MyDB.mealDB.Add(M);
            Meal m = M;
            foreach (var item in dic)//הוספת כל סוגי הרכיבים לטבלת קשר
            {
                DetailTypeIng ltt = new DetailTypeIng();
                ltt.MealCode = m;
                ltt.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById(item.Key);
                ltt.AmountToChoice = item.Value;
                ltt.NeedThis = a;
                bool y = MyDB.detailTypeIngDB.Add(ltt);
                if (!y)
                    return false;
            }
            return x;
        }
        public bool AddMeal3(Meal M, Dictionary<int, int> dic, Dictionary<int, bool> a)
        {
            bool x = MyDB.mealDB.Add(M);
            Meal m = M;
            foreach (var item in dic)//הוספת כל סוגי הרכיבים לטבלת קשר
            {
                DetailTypeIng ltt = new DetailTypeIng();
                ltt.MealCode = m;
                ltt.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById(item.Key);
                ltt.AmountToChoice = item.Value;
                ltt.NeedThis = a.FirstOrDefault(b => b.Key == item.Key).Value;
                bool y = MyDB.detailTypeIngDB.Add(ltt);
                if (!y)
                    return false;
            }
            return x;
        }
        public bool AddTypeIngredient(TypeIngredient ti)
        {
            return MyDB.typeIngredientDB.Add(ti);
        }
        public bool AddOrder(MyOrders o)
        {
            return MyDB.MyOrdersDB.Add(o);
        }
        public bool AddDetailProduct(DetailProduct dp)
        {
            return MyDB.detailProductDB.Add(dp);
        }
        public bool AddDetailMeal(DetailMeal dm)
        {
            return MyDB.detailMealDB.Add(dm);
        }
        public bool AddDetailIngredient(DetailIngredient di)
        {
            return MyDB.detailIngredientDB.Add(di);
        }
        public bool AddIngredient(Ingredient i)
        {
            return MyDB.ingredientDB.Add(i);
        }



        //עדכון
        public bool UpdateCustomers(Customers c)
        {
            return MyDB.customersDB.Update(c);
        }
        public bool UpdateIngredients(Ingredient i)
        {
            return MyDB.ingredientDB.Update(i);
        }
        public bool Updatems(Meal m)
        {
            return MyDB.mealDB.Update(m);
        }
        public bool UpdateMeals(Meal m, Dictionary<int, int> dic)
        {
            var t = MyDB.mealDB.Update(m, dic);
            return t;
        }
        public bool UpdateMeals2(Meal M, Dictionary<int, int> dic, bool a)
        {
            bool o = MyDB.mealDB.Update(M);
            Meal m = M;
            List<DetailTypeIng> detail = MyDB.detailTypeIngDB.GetList().Where(x => x.MealCode.MealName == m.MealName).ToList();//כל סוגי הרכיבים השייכים למנה זו
            if (detail.Count != 0)
            {
                foreach (var item in dic)
                {
                    //בדיקה האם סוג הרכיב הזה כתוב עבור המנה הזו
                    if (detail.FirstOrDefault(x => x.TypeIngCode.TypeIngCode == item.Key) != null)
                    {
                        DetailTypeIng ltt = new DetailTypeIng();
                        ltt.MealCode = m;
                        ltt.TypeIngCode = detail.FirstOrDefault(x => x.TypeIngCode.TypeIngCode == item.Key).TypeIngCode;
                        ltt.AmountToChoice = item.Value;
                        ltt.NeedThis = true;
                        bool y = MyDB.detailTypeIngDB.Update(ltt);
                        if (!y)
                            return false;
                    }
                    else
                    {
                        DetailTypeIng ltt = new DetailTypeIng();
                        ltt.MealCode = m;
                        ltt.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById(item.Key);
                        ltt.AmountToChoice = item.Value;
                        bool y = MyDB.detailTypeIngDB.Add(ltt);
                        if (!y)
                            return false;
                    }
                }
            }
            else
            {
                foreach (var item in dic)//הוספת כל סוגי הרכיבים לטבלת קשר
                {
                    DetailTypeIng ltt = new DetailTypeIng();
                    ltt.MealCode = m;
                    ltt.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById(item.Key);
                    ltt.AmountToChoice = item.Value;
                    ltt.NeedThis = a;
                    bool y = MyDB.detailTypeIngDB.Add(ltt);
                    if (!y)
                        return false;
                }
            }
            return o;
        }


        public bool UpdateMeals3(Meal M, Dictionary<int, int> dic, Dictionary<int, bool> a)
        {
            bool o = MyDB.mealDB.Update(M);
            Meal m = M;
            List<DetailTypeIng> detail = MyDB.detailTypeIngDB.GetList().Where(x => x.MealCode.MealName == m.MealName).ToList();//כל סוגי הרכיבים השייכים למנה זו
            if (detail.Count != 0)
            {

                foreach (var item in dic)
                {
                    //בדיקה האם סוג הרכיב הזה כתוב עבור המנה הזו
                    if (detail.FirstOrDefault(x => x.TypeIngCode.TypeIngCode == item.Key) != null)
                    {
                        DetailTypeIng ltt = new DetailTypeIng();
                        ltt.MealCode = m;
                        ltt.TypeIngCode = detail.FirstOrDefault(x => x.TypeIngCode.TypeIngCode == item.Key).TypeIngCode;
                        ltt.AmountToChoice = item.Value;
                        ltt.NeedThis = a.FirstOrDefault(b => b.Key == item.Key).Value;
                        bool y = MyDB.detailTypeIngDB.Update(ltt);
                        if (!y)
                            return false;
                    }
                    else
                    {
                        DetailTypeIng ltt = new DetailTypeIng();
                        ltt.MealCode = m;
                        ltt.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById(item.Key);
                        ltt.AmountToChoice = item.Value;
                        ltt.NeedThis = a.FirstOrDefault(b => b.Key == item.Key).Value;
                        bool y = MyDB.detailTypeIngDB.Add(ltt);
                        if (!y)
                            return false;
                    }
                }

            }
            else
            {

                foreach (var item in dic)//הוספת כל סוגי הרכיבים לטבלת קשר
                {
                    DetailTypeIng ltt = new DetailTypeIng();
                    ltt.MealCode = m;
                    ltt.TypeIngCode = MyDB.typeIngredientDB.GetTypeIngredientById(item.Key);
                    ltt.AmountToChoice = item.Value;
                    ltt.NeedThis = a.FirstOrDefault(b => b.Key == item.Key).Value;
                    bool y = MyDB.detailTypeIngDB.Add(ltt);
                    if (!y)
                        return false;
                }



            }
            return o;
        }
        public bool UpdateProducts(Product p)
        {
            return MyDB.productBD.Update(p);
        }
        public bool UpdateTypeIng(TypeIngredient ti)
        {
            return MyDB.typeIngredientDB.Update(ti);
        }
        public bool UpdateUnitsInStockInMeal(Meal m)
        {
            return MyDB.mealDB.Update(m);
        }


        //מחיקה
        public bool DeleteProduct(Product p)
        {
            return MyDB.productBD.Delete(p);
        }
        public bool DeleteDProduct(DetailProduct dp)
        {
            return MyDB.detailProductDB.Delete(dp);
        }
        public bool DeleteDMeal(DetailMeal dm)
        {
            return MyDB.detailMealDB.Delete(dm);
        }
        public bool DeleteOrder(MyOrders o)
        {
            return MyDB.MyOrdersDB.Delete(o);

        }
        public bool DeleteCustomer(Customers c)
        {
            return MyDB.customersDB.Delete(c);
        }
        public bool DeleteMeal(Meal m)
        {
            return MyDB.mealDB.Delete(m);
        }

        public bool DeleteIngredient(Ingredient i)
        {
            return MyDB.ingredientDB.Delete(i);
        }

        public bool DeleteTypeIngredient(TypeIngredient ti)
        {
            return MyDB.typeIngredientDB.Delete(ti);
        }
        public List<DetailTypeIng> DetailTypeIngToMeal(Meal m)
        {
            return MyDB.detailTypeIngDB.GetList().Where(x => x.MealCode.MealCode == m.MealCode && x.AmountToChoice > 0 && x.TypeIngCode.Active == true).ToList();
        }




        public List<DetailMeal> DetailMealToOrder(MyOrders myOrders)
        {
            return MyDB.detailMealDB.GetList().Where(x => x.OrderCode.OrderCode == myOrders.OrderCode).ToList();
        }
        public List<DetailProduct> DetailProductToOrder(MyOrders myOrders)
        {
            return MyDB.detailProductDB.GetList().Where(x => x.OrderCode.OrderCode == myOrders.OrderCode).ToList();
        }
        public List<DetailTypeIng> DetailTypeIngToTypeIng(TypeIngredient m)
        {
            return MyDB.detailTypeIngDB.GetList().Where(x => x.TypeIngCode.TypeIngCode == m.TypeIngCode).ToList();
        }
        public List<DetailMeal> DetailMealToTypeOrder(MyOrders m)
        {
            return MyDB.detailMealDB.GetList().Where(x => x.OrderCode.OrderCode == m.OrderCode).ToList();
        }



        //אחרים
        public bool IsFoundCustomer(string id)
        {
            if (MyDB.customersDB.GetList().FirstOrDefault(x => x.CustomerId == id) != null)
                return true;
            return false;

        }
        public byte[] GetImage(string fileName)
        {
            string path = BaseDB.GetCurrentPath() + @"Pictures\" + fileName;
            if (File.Exists(path))
                return File.ReadAllBytes(path);//קורא את קובץ התמונה מהמקום שלה וממיר אותה למערך ביטים
            return null;//או תמונת ברירת מחדל
        }

        public void SaveImage(byte[] imageArr, string fileName)
        {
            var stream = new MemoryStream(imageArr);
            System.Drawing.Image img = System.Drawing.Image.FromStream(stream);
            string path = BaseDB.GetCurrentPath() + @"Picture\" + fileName;
            img.Save(path);
        }
        MyOrders IService1.GetOrderByCodeCustomer(string id)
        {
            return MyDB.MyOrdersDB.SelectAll().LastOrDefault(item => item.CustomerCode.CustomerId == id);
        }
        public List<MyOrders> GetOrderByCodeCustomer1(string id)
        {
            return MyDB.MyOrdersDB.SelectAll().Where(x => x.CustomerCode.CustomerId == id).ToList();
        }




        //מתמי
        MyOrders IService1.GetOrderByNameAndTime(MyOrders o)
        {
            return MyDB.MyOrdersDB.GetList().FirstOrDefault(x => x.CustomerCode == o.CustomerCode && x.DateAndTime == o.DateAndTime);
        }
        DetailMeal IService1.GetMealByOrder(MyOrders o, DetailMeal m)
        {
            return MyDB.detailMealDB.GetList().FirstOrDefault(x => x.OrderCode.OrderCode == o.OrderCode);
        }

        public int GetLastCode()
        {
            int i = MyDB.customersDB.GetList().OrderByDescending(x => x.CustomerCode).First().CustomerCode;
            return i;
        }
        public void upDi()
        {
            List<DetailTypeIng> ings = GetAllDetailTypeIngs();
            foreach (DetailTypeIng item in ings)
            {
                if (item.AmountToChoice <= 0)
                {
                    MyDB.detailTypeIngDB.Delete(item);
                }
            }
        }
    }
}
