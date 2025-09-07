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
    /// Interaction logic for IngredientList.xaml
    /// </summary>
    public partial class IngredientList : Page
    {
        //List<Ingredient> list = new List<AddIngredient>();
        List<Ingredient> list = new List<Ingredient>();

        Ingredient ingredient = new Ingredient();
        public IngredientList()
        {
            InitializeComponent();
            list = Global.sharat.GetAllIngredients().Where(x => x.Active).ToList();
            LVSIngredient.ItemsSource = list;
            check.IsChecked = true;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            txtmessenge.Text = "כמות הרכיבים" + " " + list.Count().ToString();
        }

        private void LVSIngredient_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          
        }


        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new AddIngredient());
        }

        //private void delete_Click(object sender, RoutedEventArgs e)
        //{
        //    //MessageBox.Show"האם ברצונך למחוק";
        //    Ingredient i = LVSIngredient.SelectedItem as Ingredient;
        //    MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך\nלמחוק את הרכיב מהרשימה", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
        //    if (result == MessageBoxResult.No) return;

        //    bool x = Global.sharat.DeleteIngredient(i);
        //    this.NavigationService.Navigate(new IngredientList());
        //}

        private void LVSIngredient_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Ingredient i = LVSIngredient.SelectedItem as Ingredient;
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new AddIngredient(i));
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LVSIngredient.ItemsSource = Global.sharat.GetAllIngredients().Where(x => (x.IngredientName + "" + ""  + x.TypeIngCode.TypeIngName + "" + x.IngredientCode).StartsWith(txtSearch.Text)||
           (x.IngredientCode + "" + x.IngredientName ).StartsWith(txtSearch.Text) ||
           (x.TypeIngCode.TypeIngName + "" + x.IngredientName + "" + x.IngredientCode).StartsWith(txtSearch.Text)).ToList();
            txtmessenge.Text = "כמות הרכיבים" + " " + Global.sharat.GetAllIngredients().Where(x => (x.IngredientName + ""   + x.TypeIngCode.TypeIngName + "" + x.IngredientCode).StartsWith(txtSearch.Text) ||
            (x.IngredientCode + "" + x.IngredientName).StartsWith(txtSearch.Text) ||
            (x.TypeIngCode.TypeIngName + "" + x.IngredientName +"" + x.IngredientCode).StartsWith(txtSearch.Text)).Count().ToString();
        }




        private void active_Click(object sender, RoutedEventArgs e)
        {
            this.ingredient = LVSIngredient.SelectedItem as Ingredient;
            MessageBoxResult result = MessageBox.Show("האם את בטוחה שברצונך\n לבטל את פעילות המוצר ", "התראה", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No, MessageBoxOptions.RtlReading);
            if (result == MessageBoxResult.No) return;
            ingredient.Active = false;
            bool b = Global.sharat.UpdateIngredients(ingredient);
            if (b)
            {
                NavigationService myFrame = NavigationService.GetNavigationService(this);
                myFrame.Navigate(new IngredientList());
            }
        }

        private void check_Checked(object sender, RoutedEventArgs e)
        {
            list = Global.sharat.GetAllIngredients().Where(x => x.Active).ToList();
            LVSIngredient.ItemsSource = list;
            txtmessenge.Text = "כמות הרכיבים" + " " + Global.sharat.GetAllIngredients().Where(x=>x.Active).Count().ToString();

        }

        private void check_Unchecked(object sender, RoutedEventArgs e)
        {
            list = Global.sharat.GetAllIngredients();
            LVSIngredient.ItemsSource = list;
            txtmessenge.Text = "כמות הרכיבים" + " " + Global.sharat.GetAllIngredients().Count().ToString();
        }
    }
  }
