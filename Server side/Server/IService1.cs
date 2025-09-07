using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using Model;

namespace Server
{
    [ServiceContract]
    public interface IService1
    {
        // החזרה
        [OperationContract]
        List<Product> GetAllProducts();
        [OperationContract]
        List<Product> GetAvilableProducts();
        [OperationContract]
        List<Customers> GetAllCustomers();
        [OperationContract]
        List<Meal> GetAllMeals();
        [OperationContract]
        List<Meal> GetAvilableMeals();
        [OperationContract]
        List<MyOrders> GetAllOrder();
        [OperationContract]
        List<Ingredient> GetAllIngredients();
        [OperationContract]
        List<DetailIngredient> GetAllDetailIngredients();
        [OperationContract]
        List<DetailIngredient> GetDetailIngredients();
        [OperationContract]
        List<DetailMeal> GetAllDetailMeals();
        [OperationContract]
        List<DetailProduct> GetAllDetailProduct();
        [OperationContract]
        List<DetailTypeIng> GetAllDetailTypeIngs();
        [OperationContract]
        List<TypeIngredient> GetAllTypeIngredients();
        [OperationContract]
        List<TypeIngredient> GetTypeIngredientByMeal(int MealCode);
        [OperationContract]
        int GetDetailTypeIngs1();
        [OperationContract]
        List<Meal> GetMeal();
        [OperationContract]
        List<TypeIngredient> GetTypeIngs();
        [OperationContract]
        List<DetailTypeIng> GetDetailTypeIngs();
        [OperationContract]
        int GetPriceToMeal(Meal m);
        [OperationContract]
        List<Customers> GetCustomersByOrder();
        [OperationContract]
        int GetAmountOfDetailTypeIngs(TypeIngredient t, Meal meal);
        [OperationContract]
        List<Ingredient> GetIngOfTypeIng(DetailTypeIng dt);
        [OperationContract]
        Customers GetCustomerById(string password);
        [OperationContract]
        List<TypeIngredient> GetTypeIngredients();
        [OperationContract]
        List<Meal> TypeIngToMeal(TypeIngredient ti);
        [OperationContract]
        List<Product> GetActivProducts();
        [OperationContract]
        List<Meal> GetActivMeals();
        [OperationContract]
        List<Ingredient> GetActivIngredients();
        [OperationContract]
        List<TypeIngredient> GetActivTypeIngs();




        //הוספה
        [OperationContract]
        bool AddCustomer(Customers c);
        [OperationContract]
        bool AddProduct(Product p);
        [OperationContract]
        bool AddMeal(Meal M, Dictionary<int, int> dic);
        [OperationContract]
        bool AddMeal2(Meal M, Dictionary<int, int> dic, bool a);
        [OperationContract]
        bool AddIngredient(Ingredient i);
        [OperationContract]
        bool AddDetailIngredient(DetailIngredient di);
        [OperationContract]
        bool AddDetailMeal(DetailMeal dm);
        [OperationContract]
        bool AddDetailProduct(DetailProduct dp);
        [OperationContract]
        bool AddOrder(MyOrders o);
        [OperationContract]
        bool AddMeal3(Meal M, Dictionary<int, int> dic, Dictionary<int, bool> a);
        [OperationContract]
        bool AddTypeIngredient(TypeIngredient ti);


        //עידכון
        [OperationContract]
        bool UpdateCustomers(Customers c);
        [OperationContract]
        bool UpdateIngredients(Ingredient i);
        [OperationContract]
        bool Updatems(Meal m);
        [OperationContract]
        bool UpdateMeals(Meal m, Dictionary<int, int> dic);
        [OperationContract]
        bool UpdateMeals2(Meal M, Dictionary<int, int> dic, bool a);
        [OperationContract]
        bool UpdateMeals3(Meal M, Dictionary<int, int> dic, Dictionary<int, bool> a);
        [OperationContract]
        bool UpdateTypeIng(TypeIngredient ti);
        [OperationContract]
        bool UpdateProducts(Product p);
        [OperationContract]
        bool UpdateUnitsInStockInMeal(Meal m);
        //מחיקה
        [OperationContract]
        bool DeleteProduct(Product p);
        [OperationContract]
        bool DeleteDProduct(DetailProduct dp);
        [OperationContract]
        bool DeleteDMeal(DetailMeal dm);
        [OperationContract]
        bool DeleteOrder(MyOrders o);
        [OperationContract]
        bool DeleteCustomer(Customers c);
        [OperationContract]
        bool DeleteMeal(Meal m);
        [OperationContract]
        bool DeleteIngredient(Ingredient i);
        [OperationContract]
        bool DeleteTypeIngredient(TypeIngredient ti);
        [OperationContract]
        List<DetailTypeIng> DetailTypeIngToMeal(Meal m);
        [OperationContract]
        List<DetailMeal> DetailMealToOrder(MyOrders myOrders);
        [OperationContract]
        List<DetailProduct> DetailProductToOrder(MyOrders myOrders);
        [OperationContract]
        List<DetailTypeIng> DetailTypeIngToTypeIng(TypeIngredient m);
        [OperationContract]
        List<DetailMeal> DetailMealToTypeOrder(MyOrders m);

        //אחרים
        [OperationContract]
        bool IsFoundCustomer(string phone);
        [OperationContract]
        byte[] GetImage(string fileName);
        [OperationContract]
        void SaveImage(byte[] imageArr, string fileName);
        [OperationContract]
        MyOrders GetOrderByCodeCustomer(string id);
        [OperationContract]
        List<MyOrders> GetOrderByCodeCustomer1(string id);



        [OperationContract]
        MyOrders GetOrderByNameAndTime(MyOrders o);
        [OperationContract]
        DetailMeal GetMealByOrder(MyOrders o, DetailMeal m);
        [OperationContract]
        int GetLastCode();
        [OperationContract]
        void upDi();
    }



}
