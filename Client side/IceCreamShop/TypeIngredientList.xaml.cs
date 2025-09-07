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
    /// Interaction logic for TypeIngredientList.xaml
    /// </summary>
    public partial class TypeIngredientList : Page
    {
        List<TypeIngredient> list = new List<TypeIngredient>();
        List<Meal> meals = new List<Meal>();
        List<DetailTypeIng> detailTypeIngs = new List<DetailTypeIng>();
        TypeIngredient typeIngredient = new TypeIngredient();
        //List<DetailTypeIng> detailTypeIngs = new List<DetailTypeIng>();

        public TypeIngredientList()
        {
            InitializeComponent();
            list = Global.sharat.GetAllTypeIngredients().Where(x=>x.Active).ToList();
            LVSTypeIng.ItemsSource = list;
            check.IsChecked = true;
            //detailTypeIngs = Global.sharat.GetAllDetailTypeIngs().ToList();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //LVSTypeIng.ItemsSource = Global.sharat.GetAllTypeIngredients();
            txtmessenge.Text = "כמות סוגי רכיבים" + " " + list.Count().ToString();
        }

        private void LVSTypeIng_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            myFrame.Navigate(new Amount(LVSTypeIng.SelectedItem as TypeIngredient));
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LVSTypeIng.ItemsSource = Global.sharat.GetAllTypeIngredients().Where(x => (x.TypeIngName + "" + x.TypeIngCode).StartsWith(txtSearch.Text) ||
           (x.TypeIngCode + "" + x.TypeIngName).StartsWith(txtSearch.Text)).ToList();

            txtmessenge.Text = "כמות סוגי רכיבים" + " " + Global.sharat.GetAllTypeIngredients().Where(x => (x.TypeIngName + "" + x.TypeIngCode).StartsWith(txtSearch.Text) ||
           (x.TypeIngCode + "" + x.TypeIngName).StartsWith(txtSearch.Text)).Count().ToString();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new AddTypeIngredient());
        }

        //private void delete_Click(object sender, RoutedEventArgs e)
        //{
        //    TypeIngredient ti = LVSTypeIng.SelectedItem as TypeIngredient;
        //    MessageBoxResult result = MessageBox.Show("האם אתה בטוח שברצונך\nלמחוק את סוג הרכיב מהרשימה", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
        //    if (result == MessageBoxResult.No) return;
        //    foreach (DetailTypeIng item in detailTypeIngs)
        //    {
        //        foreach (Meal item2 in meals)
        //        {
        //            if (item.MealCode == item2 && item.AmountToChoice > 0)
        //            {
        //                //if (Global.typeIngDic.TryGetValue(t.TypeIngCode, out int value))
        //                //{
        //                Global.typeIngDic[item.TypeIngCode.TypeIngCode] = 0;
        //                //}
        //                ////אם לא מוסיף חדש
        //                //else
        //                //{
        //                //    Global.typeIngDic.Add(t.TypeIngCode, c);
        //                //}
        //                bool o = Global.sharat.UpdateMeals(item2, Global.typeIngDic);
        //                bool p = Global.sharat.UpdateTypeIng(item.TypeIngCode);
        //            }
        //        }
        //    }
        //    bool x = Global.sharat.DeleteTypeIngredient(ti);
        //    this.NavigationService.Navigate(new TypeIngredientList());
        //}

        private void LVSTypeIng_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            TypeIngredient ti = LVSTypeIng.SelectedItem as TypeIngredient;
            int d = Global.sharat.GetDetailTypeIngs1();
            //NavigationService myFrame = NavigationService.GetNavigationService(this);
            this.NavigationService.Navigate(new AddTypeIngredient(ti));
        }

        private void active_Click(object sender, RoutedEventArgs e)
        {
            this.typeIngredient = LVSTypeIng.SelectedItem as TypeIngredient;
            MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך\n לבטל את פעילות המוצר ", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
            if (result == MessageBoxResult.No) return;
            typeIngredient.Active = false;
            bool b = Global.sharat.UpdateTypeIng(typeIngredient);
            if (b)
            {
                NavigationService myFrame = NavigationService.GetNavigationService(this);
                myFrame.Navigate(new TypeIngredientList());
            }
        }

        private void check_Checked(object sender, RoutedEventArgs e)
        {
            list = Global.sharat.GetAllTypeIngredients().Where(x => x.Active).ToList();
            LVSTypeIng.ItemsSource = list;
            txtmessenge.Text = "כמות הרכיבים" + " " + Global.sharat.GetAllTypeIngredients().Where(x => x.Active).Count().ToString();

        }

        private void check_Unchecked(object sender, RoutedEventArgs e)
        {
            list = Global.sharat.GetAllTypeIngredients();
            LVSTypeIng.ItemsSource = list;
            txtmessenge.Text = "כמות הרכיבים" + " " + Global.sharat.GetAllTypeIngredients().Count().ToString();
        }

     
    }
}


