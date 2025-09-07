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
    /// Interaction logic for AddMeal.xaml
    /// </summary>
    public partial class AddMeal : Page
    {
        //public TypeIngredient typeIngredient;
        int status = 1;
        Meal m = new Meal();
        public List<TypeIngredient> typeIngredients;//המנות שנבחרו
        bool y;

        public AddMeal()
        {
            InitializeComponent();
            save.Content = "שמור";
            //typeIngredient = null;
            this.m = new Meal();
            this.DataContext = m;
            //List<int> Amount = new List<int>();
            //typeIngredient = new TypeIngredient();//מאתחל את רשימת הקודים שנבחרו
            typeIngredients = new List<TypeIngredient>();//מאתחל את רשימת המנות שנבחרו
            //טעינת המנות
            List<TypeIngredient> LangList = Global.sharat.GetTypeIngredients();
            foreach (var item in LangList)
            {//מיצרת יוזר חדש ומוסיפה לסטק 
                stctypeing.Children.Add(new UserControl2(this, item, m));
            }
        }

        public AddMeal(Meal mealToUp)
        {
            InitializeComponent();
            save.Content = "עדכן";
            this.m = mealToUp;
            this.DataContext = m;
            if (m.Picture2 != " ")
            {
                image1.Source = MyImage.GetImage(m.Picture2);
            }
            status = 2;
            typeIngredients = Global.sharat.GetTypeIngredientByMeal(m.MealCode);
            //טעינת סוגי הרכיבים
            List<TypeIngredient> langList = Global.sharat.GetTypeIngredients();
            foreach (var item in langList)
            {
                //if (Global.typeIngDic.FirstOrDefault(x => x.Value == int) != null)
                //    stctypeing.Children.Add(new UserControl2(this, item, true));
                //else
                //    stctypeing.Children.Add(new UserControl2(this, item, false));
                if (typeIngredients.FirstOrDefault(x => x.TypeIngCode == item.TypeIngCode) != null)
                    stctypeing.Children.Add(new UserControl2(this, item, true,m));
                else
                    stctypeing.Children.Add(new UserControl2(this, item, m));
            }
        }
        //public AddMeal(Meal mealToUp)
        //{
        //    InitializeComponent();
        //    save.Content = "עדכן";
        //    this.m = mealToUp;
        //    this.DataContext = m;
        //    if (m.Picture2 != " ")
        //    {
        //        image1.Source = MyImage.GetImage(m.Picture2);
        //    }
        //    status = 2;
        //    typeIngredients = Global.sharat.GetTypeIngredientByMeal(m.MealCode);
        //    //טעינת סוגי הרכיבים
        //    List<TypeIngredient> langList = Global.sharat.GetTypeIngredients();
        //    foreach (var item in langList)
        //    {
        //        foreach(var item2 in typeIngredients)
        //        {
        //            if(item==item2)
        //                stctypeing.Children.Add(new UserControl2(this, item, true,m));
        //            else
        //                stctypeing.Children.Add(new UserControl2(this, item, m));
        //        }
        //    }
        //}
        public void Need(bool y)
        {
            this.y = y;
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {

            if (m.MealName == null || m.Price == 0)
            {
                message.Text = "שם מנה ומחיר הינם שדות חובה ";
            }
            else
            {
                if (UnitsInStock.Text == "0" && m.Available == true)
                    txtmassege.Visibility = Visibility.Visible;
                else
                {
                    bool x = false;
                    if (status == 1)
                    {
                        x = Global.sharat.AddMeal3(m, Global.typeIngDic, Global.needDic);
                    }
                    if (status == 2)
                        x = Global.sharat.UpdateMeals3(m, Global.typeIngDic, Global.needDic);
                    if (x)
                    {
                        try
                        {
                            MyImage.SendImage(m.Picture2);
                        }
                        catch
                        {
                            Global.sharat.upDi();
                            NavigationService nav = NavigationService.GetNavigationService(this);
                            nav.Navigate(new MealList());
                        }
                        //message.Text = "הפרטים נשמרו בהצלחה";


                        ////c = customerToUp;
                        //this.DataContext = m;

                    }
                    else
                        message.Text = "אירעה תקלה במהלך השמירה הנתונים לא נשמרו\n ייתכן שהנתונים שהזנת חסרים או שגויים";
                }
            }


        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            m.Picture2 = MyImage.UploadImage_Dlg();
            image1.Source = MyImage.GetImage(m.Picture2);
        }

        private void yes_Checked(object sender, RoutedEventArgs e)
        {
            UnitsInStock.Visibility = Visibility.Visible;
            sum.Visibility = Visibility.Visible;
        }

        private void yes_Unchecked(object sender, RoutedEventArgs e)
        {
            UnitsInStock.Visibility = Visibility.Collapsed;
            sum.Visibility = Visibility.Collapsed;
        }
    }



}
