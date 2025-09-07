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
using static System.Net.Mime.MediaTypeNames;


namespace IceCreamShop
{
    /// <summary>
    /// Interaction logic for UCProductSal.xaml
    /// </summary>
    public partial class UCProductSal : UserControl
    {
        List<DetailProduct> listS;
        Product product;
        DetailProduct dip;
        CustomerEnter myParent;
        int a;//כמות לבחירה
        //int c = 0;//מחיר לאחר הוספה
        public UCProductSal(DetailProduct dp, CustomerEnter myParent)
        {
            InitializeComponent();
            this.product = dp.ProductCode;
            this.DataContext = product;
            this.dip = dp;
            this.DataContext = dip;
            txtdetails.Text = product.ProductName;
            this.myParent = myParent;
            //cbExtra.IsChecked = true;
            txtamount.Content = dip.Amount;
            listS = new List<DetailProduct>();
            a = dip.Amount;
        }
        //private void cbExtra_Checked(object sender, RoutedEventArgs e)
        //{
        //    //this.btnDeleteMeal_Click(dip);
        //}
        private void פלוס_Click(object sender, RoutedEventArgs e)
        {
            //הוספה
            if (product.UnitsInStock > 0)
            {
                a++;
                txtamount.Content = a;
                Global.FinalPrice += dip.ProductCode.Price;
                myParent.price.Content = Global.FinalPrice + " " + "שח";
                dip.Amount = a;
                product.UnitsInStock -= 1;
                Global.proAmount.FirstOrDefault(x => x.ProductCode == product.ProductCode).UnitsInStock -= 1;
                //bool x = Global.sharat.UpdateProducts(product);
            }
            else
                stock.Visibility = Visibility.Visible;
        }
        private void מינוס_Click(object sender, RoutedEventArgs e)
        {
            //הפחתה
            if (a > 1)
            {
                stock.Visibility = Visibility.Collapsed;
                a--;
                product.UnitsInStock += 1;
                Global.proAmount.FirstOrDefault(x => x.ProductCode == product.ProductCode).UnitsInStock += 1;
                //bool x = Global.sharat.UpdateProducts(product);
                txtamount.Content = a;
                Global.FinalPrice -= dip.ProductCode.Price;
                myParent.price.Content = Global.FinalPrice + " " + "שח";
                dip.Amount = a;
            }
        }
        //private void btnDeleteMeal_Click(object sender, RoutedEventArgs e)
        //{
        //    if (wrp.Visibility == Visibility.Visible)
        //    {
        //        listS.Add(dip);
        //        wrp.Visibility = Visibility.Collapsed;
        //    }
        //    for(int i=0;i<a;i++)
        //    {
        //        foreach (DetailProduct item in listS)
        //        {
        //            Global.lp.Remove(item);
        //            Global.FinalPrice -= item.ProductCode.Price;
        //        }
        //        myParent.price.Content = Global.FinalPrice + " " + "שח";
        //    }
        //}

        private void btnDeleteproduct_Click(object sender, RoutedEventArgs e)
        {
            if (wrp.Visibility == Visibility.Visible)
            {
                listS.Add(dip);
                wrp.Visibility = Visibility.Collapsed;
            }
            for (int i = 0; i < a; i++)
            {
                foreach (DetailProduct item in listS)
                {
                    Global.lp.Remove(item);
                    Global.FinalPrice -= item.ProductCode.Price;
                }
                product.UnitsInStock +=a;
                //bool x = Global.sharat.UpdateProducts(product);
                Global.proAmount.FirstOrDefault(x => x.ProductCode == product.ProductCode).UnitsInStock += a;
                myParent.price.Content = Global.FinalPrice + " " + "שח";
            }
        }

    }

}
