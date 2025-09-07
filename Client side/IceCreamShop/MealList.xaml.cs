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
    /// Interaction logic for MealList.xaml
    /// </summary>
    public partial class MealList : Page
    {
        List<Meal> list = new List<Meal>();
        Meal meal = new Meal();
        public MealList()
        {
            InitializeComponent();
            list = Global.sharat.GetAllMeals().Where(x=>x.Active).ToList();
            LVSMeal.ItemsSource = list;
            check.IsChecked = true;
        }

        public void linqOptions()
        {
            Meal m = new Meal();
            list.Add(m);//הוספה לליסט
            list.Sort();//ממיין את המערך לפי הערך הדיפולטיבי שלו למיון ליסט - משהו מספרי

            var a = list.Where(t => t.MealName == "").ToList();
            list.Where(y => y.Available == true);//שולף רק את מה שעונה על התנאי
            var e = list.OrderBy(t => t.MealName);
            //list.ForEach(p => p.Cell_phone += 1);
            list.FirstOrDefault(l => l.Available == true);

        }


        private void LVSMeal_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            myFrame.Navigate(new TIList(LVSMeal.SelectedItem as Meal));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //LVSMeal.ItemsSource = Global.sharat.GetAllMeals();
            txtmessenge.Text = "כמות המנות" + " " + list.Count().ToString();
        }

        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    string MealName = txtname.Text;
        //    string Price = txtprice.Text;
        //    LVSMeal.ItemsSource = Global.sharat.GetAllMeals().Where(c =>(string.IsNullOrEmpty(MealName) || c.MealName.Contains(MealName)) &&
        //                                                            (string.IsNullOrEmpty(Price) || c.Price.ToString().Contains(Price))).ToList();

        //    txtmessenge.Text = "כמות הלקוחות" + " " + Global.sharat.GetAllMeals().Where(c => (string.IsNullOrEmpty(MealName) || c.MealName.Contains(MealName)) &&
        //                                                             (string.IsNullOrEmpty(Price) || c.Price.ToString().Contains(Price))).Count().ToString();


        //}
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LVSMeal.ItemsSource = Global.sharat.GetAllMeals().Where(x => (x.MealName + "" + x.Price ).StartsWith(txtSearch.Text) ||(x.Price + " " + x.MealName).StartsWith(txtSearch.Text)).ToList();
            txtmessenge.Text = "כמות המנות" + " " +  Global.sharat.GetAllMeals().Where(x => (x.MealName + "" + x.Price).StartsWith(txtSearch.Text) || (x.Price + " " + x.MealName).StartsWith(txtSearch.Text)).Count().ToString();

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService Myfram = NavigationService.GetNavigationService(this);
            Myfram.Navigate(new AddMeal());
        }

       
        private void LVSMeal_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //if (LVSMeal.SelectedItem != null)
            //{
            //    NavigationService Myfram = NavigationService.GetNavigationService(this);
            //    Myfram.Navigate(new AddMeal(LVSMeal.SelectedItem as Meal));
            //}
            Meal m = LVSMeal.SelectedItem as Meal;
            NavigationService myFrame = NavigationService.GetNavigationService(this);
            myFrame.Navigate(new AddMeal(m));
        }

        private void LVSMeal_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
           
            myFrame.Navigate(new TIList(LVSMeal.SelectedItem as Meal));
            
        }

        //private void delete_Click(object sender, RoutedEventArgs e)
        //{
        //    MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך\nלמחוק את המנה מהרשימה", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
        //    if (result == MessageBoxResult.No) return;

        //    Meal m = LVSMeal.SelectedItem as Meal;
        //    bool x = Global.sharat.DeleteMeal(m);
        //    //list = Global.sharat.GetAllMeals().ToList();
        //    //this.NavigationService.Navigate(new MealList());
        //    list = Global.sharat.GetMeal();
        //    LVSMeal.ItemsSource = list;

        //}

        private void active_Click(object sender, RoutedEventArgs e)
        {
            this.meal = LVSMeal.SelectedItem as Meal;
            MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך\n לבטל את פעילות המוצר ", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
            if (result == MessageBoxResult.No) return;
            meal.Active = false;
            bool b = Global.sharat.UpdateMeals(meal, Global.typeIngDic);
            if (b)
            {
                NavigationService myFrame = NavigationService.GetNavigationService(this);
                myFrame.Navigate(new MealList());
            }
        }

        private void check_Checked(object sender, RoutedEventArgs e)
        {
            list = Global.sharat.GetAllMeals().Where(x => x.Active).ToList();
            LVSMeal.ItemsSource = list;
            txtmessenge.Text = "כמות הרכיבים" + " " + Global.sharat.GetAllMeals().Where(x => x.Active).Count().ToString();

        }

        private void check_Unchecked(object sender, RoutedEventArgs e)
        {
            list = Global.sharat.GetAllMeals();
            LVSMeal.ItemsSource = list;
            txtmessenge.Text = "כמות הרכיבים" + " " + Global.sharat.GetAllMeals().Count().ToString();

        }
    }
}
