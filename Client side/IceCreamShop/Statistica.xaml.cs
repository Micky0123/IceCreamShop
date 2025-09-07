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
    /// Interaction logic for Statistica.xaml
    /// </summary>
    public partial class Statistica : Page
    {
        Meal meal = new Meal();//מנה נבחרת
        List<Meal> meals;//כל המנות
        List<DetailMeal> detailMeals; // פרטי כל כל המנות
        List<DetailMeal> detailMeals1;//פרטי המנות המתאימות למנה זו
        double a;//כמות שבחרו ממנה זו
        double d1 = 0;//הממוצע הקודם של מנה
        double d2;//הממוצע החדש של מנה

        Product product = new Product();
        List<Product> products;//כל המוצרים
        List<DetailProduct> detailProducts; // פרטי כל כל המוצרים
        List<DetailProduct> detailProducts2;//פרטי המוצרים המתאימות למנה זו
        double ap;//כמות שבחרו ממוצר זו
        double bp;//כמו ממוצר זו
        double d1p = 0;//הממוצע הקודם של מוצר
        double d2p;//הממוצע החדש של מוצר
        double b3 = 0;//כמות כל המנות
        double b4 = 0;//כמות כל המוצרים
        Dictionary<string, double> perut3 = new Dictionary<string, double>();
        Dictionary<string, double> perut2 = new Dictionary<string, double>();

        public Statistica()
        {
            InitializeComponent();
            this.meals = Global.sharat.GetAllMeals();
            this.detailMeals = Global.sharat.GetAllDetailMeals();
            this.products = Global.sharat.GetAllProducts();
            this.detailProducts = Global.sharat.GetAllDetailProduct();
            foreach (DetailMeal detail in detailMeals)//מעבר על בל המנות
            {
                b3 += detail.Amount;
            }
            foreach (Meal item in meals)//בדיקת המנות הנפוץ והוספה של כל המנות והמס שלהם
            {
                a = 0;
                detailMeals1 = detailMeals.Where(x => x.MealCode.MealCode == item.MealCode).ToList();
                if (detailMeals1.Count > 0)
                {
                    foreach (DetailMeal item2 in detailMeals1)
                    {
                        a += item2.Amount;
                    }
                    this.d2 = Convert.ToDouble(b3 / a);
                    if (a > d1)
                    {
                        this.meal = item;
                        d1 = a;
                        perut2.Add(this.meal.MealName,a );
                    }
                    else
                    {
                        perut2.Add(item.MealName, a);
                    }
                }
                else
                {
                    perut2.Add(item.MealName, a);
                }
            }
            foreach (DetailProduct detail in detailProducts)//מעבר על כל המוצרים
            {
                b4 += detail.Amount;
            }
            foreach (Product item in products)
            {
                ap = 0;
                detailProducts2 = detailProducts.Where(x => x.ProductCode.ProductCode == item.ProductCode).ToList();
                if (detailProducts2.Count > 0)
                {
                    foreach (DetailProduct item2 in detailProducts2)
                    {
                        ap += item2.Amount;
                    }
                    this.d2p = Convert.ToDouble(b4 / ap);
                    if (ap > d1p)
                    {
                        this.product = item;
                        d1p = ap;
                        perut3.Add(this.product.ProductName, ap);
                    }
                    else
                    {
                        perut3.Add(item.ProductName, ap);
                    }
                }
                else
                {
                    perut3.Add(item.ProductName, ap);
                }
            }
            foreach (var item3 in perut2.OrderBy(x => x.Value))
            {
                allMeal2.Text += item3.Value.ToString() + "/" + b3 + " " + item3.Key.ToString() + "\n";
            }
            foreach (var item3 in perut3.OrderBy(x => x.Value))
            {

                allProduct.Text += item3.Value.ToString() + "/" + b4 + " " + item3.Key.ToString() + "\n";
            }
            bestProduct.Text = "המוצר הנבחר ביותר הוא" + " " + this.product.ProductName;
            bestMeal.Text = "המנה הנבחרת ביותר היא" + " " + this.meal.MealName;
        }
    }
}
