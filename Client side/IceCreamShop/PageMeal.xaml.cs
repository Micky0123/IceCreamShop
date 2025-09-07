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
    /// Interaction logic for PageMeal.xaml
    /// </summary>
    public partial class PageMeal : Page
    {
        Meal m = new Meal();//מנה זו
        int a = 1;//כמות לבחירה
        int c = 0;//מחיר סופי למנה
        List<Ingredient> listin = new List<Ingredient>();//רשימת רכיבים למנה זו
        public DetailMeal dm = new DetailMeal();//פרטי מנה זו
        List<DetailTypeIng> detailTypeIng;//פרטי  סוגי רכיבים זו
        bool boo = false;
        public PageMeal()
        {
            InitializeComponent();
        }
        public PageMeal(Meal meal)
        {
            InitializeComponent();
            this.m = meal;
            this.DataContext = m;
            //this.a = m.UnitsInStock;
            img.Source = MyImage.GetImage(m.Picture2);
            int b = Global.sharat.GetPriceToMeal(m);
            if (m.Available && Global.mealAmount.FirstOrDefault(x => x.MealCode == m.MealCode).UnitsInStock > 0)
                keep.Content = a;
            else
                keep.Content = 0;
            if (m.Available && Global.mealAmount.FirstOrDefault(x => x.MealCode == m.MealCode).UnitsInStock > 0)
                add.Content = "הוספת מנה " + " " + b + "שח";
            else
                add.Content = "מנה זו אזלה מהמלאי";
            dm.MealCode = m;
            dm.Amount = a;
            //listin = new List<Ingredient>();
            List<DetailTypeIng> detailTypeIngs = Global.sharat.DetailTypeIngToMeal(m).Where(x => x.TypeIngCode.Active).OrderBy(x => x.AmountToChoice).ToList();
            this.detailTypeIng = detailTypeIngs;
            foreach (var item in detailTypeIngs)
            {
                gridTypeIngName.Children.Add(new UCTypeIng(this, item, m));
            }
        }
        //public PageMeal(Meal meal, List<Ingredient> ingredients, int w)
        //{
        //    InitializeComponent();
        //    this.m = meal;
        //    this.DataContext = m;
        //    a = w;
        //    img.Source = MyImage.GetImage(m.Picture2);
        //    int b = Global.sharat.GetPriceToMeal(m);//מחיר למנה
        //    keep.Content = a;
        //    if (m.Available)
        //        add.Content = "הוספת מנה " + " " + b * a + "שח";
        //    else
        //        add.Content = "מנה זו אזלה מהמלאי";
        //    dm.MealCode = m;
        //    dm.Amount = a;
        //    List<DetailTypeIng> detailTypeIngs = Global.sharat.DetailTypeIngToMeal(m).Where(x => x.TypeIngCode.Active).OrderBy(x => x.AmountToChoice).ToList();
        //    this.detailTypeIng = detailTypeIngs;
        //    List<Ingredient> ingredients1 = ingredients;//רשימת הרכיבים שנבחרו כבר
        //    foreach (var item in detailTypeIngs)
        //    {
        //        gridTypeIngName.Children.Add(new UCTypeIng(this, item, m, ingredients1));
        //    }
        //    need.Visibility = Visibility.Collapsed;
        //}
        private void add_Click(object sender, RoutedEventArgs e)
        {
            //הוספת מנה
            //if (m.Available)
            //{
            //    if (listin.Count != 0)
            //    {
            //        if (detailTypeIng.Count != 0)
            //        {
            //            foreach (DetailTypeIng item in detailTypeIng)
            //            {
            //                if (item.NeedThis)
            //                {
            //                    bool d = false;
            //                    //while (d != true)
            //                    //{
            //                        foreach (Ingredient ing in listin)
            //                        {
            //                            if (ing.TypeIngCode.TypeIngName == item.TypeIngCode.TypeIngName)
            //                                d = true;
            //                        }
            //                    //}
            //                    boo = d;
            //                    if(boo==false)
            //                    {
            //                        need.Visibility = Visibility.Visible;
            //                        break;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //if (boo)
            //{
            //    if (c == 0)
            //        Global.FinalPrice += Global.sharat.GetPriceToMeal(m);
            //    else
            //        Global.FinalPrice += c;
            //    //עובר על כל הרכיבים של מנה זו ומוסיף לרשימה בגלובל ולאחר מכן מוחק את הרכיבים של מנה זו
            //    foreach (var item in listin)
            //    {
            //        Global.ingredients1.Add(item);
            //    }
            //    listin.Clear();
            //    //מוסיף את םרטי המנה לגלובל
            //    Global.l.Add(dm);
            //    //עדכון כמות למנה זו
            //    m.UnitsInStock = m.UnitsInStock - a;
            //    bool x = Global.sharat.UpdateUnitsInStockInMeal(m);
            //    if (x)
            //    {
            //        NavigationService myFrame = NavigationService.GetNavigationService(this);
            //        myFrame.Navigate(new CustomerEnter());
            //    }
            //    //listin = new List<Ingredient>();
            //}
            if (m.Available && Global.mealAmount.FirstOrDefault(x => x.MealCode == m.MealCode).UnitsInStock > 0)
            {
                boo = true;
                dm.MealCode = m;
                if (detailTypeIng.Count != 0)//בדיקה האם יש רכיב חובה שלא נבחר
                {
                    foreach (DetailTypeIng item in detailTypeIng)
                    {
                        if (item.NeedThis)
                        {
                            bool d = false;
                            //while (d != true)
                            //{
                            foreach (Ingredient ing in listin)
                            {
                                if (ing.TypeIngCode.TypeIngName == item.TypeIngCode.TypeIngName)
                                    d = true;
                            }
                            //}
                            boo = d;
                            if (boo == false)
                            {
                                need.Visibility = Visibility.Visible;
                                break;
                            }
                        }
                    }
                }
                if (boo)
                {
                    foreach (var item in listin)
                    {
                        Global.ingredients1.Add(item);
                        if (a > 1)
                            Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode).UnitsInStock -= a - 1;
                    }
                    //listin = new List<Ingredient>();
                    dm.Amount = a;
                    Global.l.Add(dm);
                    if (c == 0)
                        Global.FinalPrice += Global.sharat.GetPriceToMeal(m);
                    else
                        Global.FinalPrice += c;
                    listin.Clear();
                    //m.UnitsInStock -=a;//עדכון מלאי
                    Global.mealAmount.FirstOrDefault(x => x.MealName == m.MealName).UnitsInStock = Global.mealAmount.FirstOrDefault(x => x.MealName == m.MealName).UnitsInStock - a;
                    //bool x = Global.sharat.UpdateUnitsInStockInMeal(m);
                    int z = Global.mealAmount.FirstOrDefault(x => x.MealCode == m.MealCode).UnitsInStock;
                    //if (x)
                    //{
                    NavigationService myFrame = NavigationService.GetNavigationService(this);
                    myFrame.Navigate(new CustomerEnter());
                    //}
                }
            }

        }
        private void פלוס_Click(object sender, RoutedEventArgs e)
        {
            bool z = false;
            //הוספה
            if (a < m.UnitsInStock)
            {

                foreach (var item in listin)
                {
                    if (Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode).UnitsInStock <= 0)
                        z = true;
                }
                if (z == false)
                {
                    a++;
                    keep.Content = a;
                    int b = Global.sharat.GetPriceToMeal(m);
                    b = b * a;
                    add.Content = "הוספת מנה " + " " + b + "שח";
                    this.c = b;
                    foreach (var item in listin)
                    {
                        Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode).UnitsInStock -= 1;
                    }
                }
                else
                    ink.Visibility = Visibility.Visible;
            }
            else
            {
                txt.Visibility = Visibility.Visible;
            }
        }
        private void מינוס_Click(object sender, RoutedEventArgs e)
        {
            //הפחתה
            txt.Visibility = Visibility.Collapsed;
            if (a > 1)
            {
                a--;
                foreach (var item in listin)
                {
                    Global.ingAmount.FirstOrDefault(x => x.IngredientCode == item.IngredientCode).UnitsInStock += 1;
                }
                keep.Content = a;
                int b = Global.sharat.GetPriceToMeal(m);
                b = b * a;
                add.Content = "הוספת מנה " + " " + b + "שח";
                this.c = b;
            }
        }

        private void out_Click(object sender, RoutedEventArgs e)
        {
            NavigationService myFrame = NavigationService.GetNavigationService(this);
            myFrame.Navigate(new CustomerEnter());
        }
        public void Abc(List<Ingredient> list)
        {
            //listin = list ;
            foreach (var item in list)
            {
                listin.Add(item);
            }
        }
        public void addToListin(Ingredient ingr)
        {
            listin.Add(ingr);
        }
    }

}

