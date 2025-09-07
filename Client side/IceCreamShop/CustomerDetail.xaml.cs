using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using IceCreamShop.ServiceReference1;

namespace IceCreamShop
{
    /// <summary>
    /// Interaction logic for CustomerDetail.xaml
    /// </summary>
    public partial class CustomerDetail : Page
    {
        MyOrders order = new MyOrders();
        MyOrders neworder = new MyOrders();
        DetailProduct detailProduct = new DetailProduct();
        DetailMeal detailMeal = new DetailMeal();
        DetailIngredient ingredient = new DetailIngredient();
        DetailIngredient detailIngredient = new DetailIngredient();
        List<DetailIngredient> dtig = new List<DetailIngredient>();
        string pay;

        public CustomerDetail(Customers c, CustomerEnter customerEnter, string pay)
        {
            InitializeComponent();
            txtName.Text = "ל" + Global.CustomerUser.PrivateName + " " + Global.CustomerUser.LastName;
            price.Content = "מחיר סופי" + " " + Global.FinalPrice + " " + "שח";
            //order = new MyOrders();
            //this.DataContext = order;
            //neworder = new MyOrders();
            //this.DataContext = neworder;
            //detailProduct = new DetailProduct();
            //detailMeal = new DetailMeal();
            //ingredient = new DetailIngredient();
            foreach (DetailMeal detailMeal in Global.l)
            {
                BigSal.Children.Add(new UCMealBagToSee(detailMeal, this));
            }
            foreach (DetailProduct detailProduct in Global.lp)
            {
                BigSal.Children.Add(new UCProductSalToSee(detailProduct, this));
            }
            this.pay = pay;

        }
        private void pay_Click(object sender, RoutedEventArgs e)
        {
            if (Global.FinalPrice > 0)
            {
                order.CustomerCode = Global.CustomerUser;
                order.DateAndTime = DateTime.Now;
                order.FinalPrice = Global.FinalPrice;
                order.PaymentMethod = pay;
                bool x = false;
                bool i = false;
                x = Global.sharat.AddOrder(order);
                if (x)
                {
                    neworder = Global.sharat.GetAllOrder().LastOrDefault();
                    foreach (DetailMeal meal in Global.l)
                    {
                        detailMeal.MealCode = meal.MealCode;
                        detailMeal.OrderCode = neworder;
                        detailMeal.Amount = meal.Amount;
                        i = Global.sharat.AddDetailMeal(detailMeal);
                        detailMeal = Global.sharat.GetAllDetailMeals().LastOrDefault();

                        foreach (Ingredient ingredient in Global.ingredients1)
                        {
                            detailIngredient.DetailMealCode = this.detailMeal;
                            detailIngredient.IngredientCode = ingredient;
                            i = Global.sharat.AddDetailIngredient(detailIngredient);
                            dtig.Add(detailIngredient);
                        }

                        //foreach (DetailIngredient detailIngredient in Global.myDetailIngredient)
                        //{
                        //    ingredient.DetailMealCode = this.detailMeal;
                        //    ingredient.IngredientCode = detailIngredient.IngredientCode;
                        //    i = Global.sharat.AddDetailIngredient(ingredient);
                        //}
                        //DetailMeal meal1 = Global.sharat.GetMealByOrder(neworder, meal);
                    }
                    foreach (DetailProduct product in Global.lp)
                    {
                        detailProduct.ProductCode = product.ProductCode;
                        detailProduct.OrderCode = neworder;
                        detailProduct.Amount = product.Amount;
                        i = Global.sharat.AddDetailProduct(detailProduct);
                    }
                    foreach (Product product1 in Global.proAmount)
                    {
                        i = Global.sharat.UpdateProducts(product1);
                    }
                    foreach (Ingredient ingredient1 in Global.ingAmount)
                    {
                        i = Global.sharat.UpdateIngredients(ingredient1);
                    }
                    foreach (Meal meal1 in Global.mealAmount)
                    {
                        i = Global.sharat.Updatems(meal1);
                    }
                    //לעבור על כל הרכיבים ולבנות עצם מהסוג פרטי רכיבים שבו יש את הקוד 
                    Global.myDetailIngredient.Clear();
                    Global.l.Clear();
                    Global.products.Clear();
                    Global.lp.Clear();
                    Global.ingredients1.Clear();
                    Global.proAmount.Clear();
                    Global.ingAmount.Clear();
                    Global.mealAmount.Clear();

                    NavigationService nav1 = NavigationService.GetNavigationService(this);
                    nav1.Navigate(new ShowThisOrder(Global.CustomerUser.CustomerId, dtig));
                }
                else
                {
                    txt.Text = "אירעה תקלה במהלך השמירה הנתונים לא נשמרו\n ייתכן שהנתונים שהזנת חסרים או שגויים";
                }

            }
            else
                txt.Text = "סל הקניות ריק חזור לדף הבית";

            //neworder.FinalPrice = Global.FinalPrice;
            //neworder.CustomerCode = Global.CustomerUser;
            // neworder.DateAndTime = DateTime.Now;
            //bool y = Global.sharat.AddOrder(neworder);
            //if (y)
            //{
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new CustomerEnter());
        }

    }
}
