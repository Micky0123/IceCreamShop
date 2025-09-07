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
    public partial class UCProductSalToSee : UserControl
    {
        List<DetailProduct> listS;
        Product product;
        DetailProduct dip;
        CustomerDetail myParent;
        int a ;//כמות לבחירה
        //int c = 0;//מחיר לאחר הוספה
        public UCProductSalToSee(DetailProduct dp, CustomerDetail myParent)
        {
            InitializeComponent();
            this.product = dp.ProductCode;
            this.DataContext = product;
            this.dip = dp;
            this.DataContext = dip;
            txtdetails.Text = product.ProductName;
            this.myParent = myParent;
            txtamount.Content = dip.Amount;
            listS = new List<DetailProduct>();
            a = dip.Amount;
        }

       
        private void פלוס_Click(object sender, RoutedEventArgs e)
        {
            if (product.UnitsInStock > 0)
            {
                //הוספה
                a++;
                txtamount.Content = a;
                Global.FinalPrice += dip.ProductCode.Price;
                Global.proAmount.FirstOrDefault(x => x.ProductCode == product.ProductCode).UnitsInStock -= 1;
                myParent.price.Content = Global.FinalPrice + " " + "שח";
                dip.Amount = a;
            }
        }
        private void מינוס_Click(object sender, RoutedEventArgs e)
        {
            //הפחתה
            if (a > 1)
                a--;
            txtamount.Content = a;
            Global.FinalPrice -= dip.ProductCode.Price;
            Global.proAmount.FirstOrDefault(x => x.ProductCode == product.ProductCode).UnitsInStock += 1;
            myParent.price.Content = Global.FinalPrice + " " + "שח";
            dip.Amount = a;
        }

        private void btnDeleteMeal_Click(object sender, RoutedEventArgs e)
        {
            if (wrp.Visibility == Visibility.Visible)
            {
                listS.Add(dip);
                wrp.Visibility = Visibility.Collapsed;
            }
            for(int i=0;i<a;i++)
            {
                foreach (DetailProduct item in listS)
                {
                    Global.lp.Remove(item);
                    Global.FinalPrice -= item.ProductCode.Price;
                }
                myParent.price.Content = Global.FinalPrice + " " + "שח";
            }
            Global.proAmount.FirstOrDefault(x => x.ProductCode == product.ProductCode).UnitsInStock += a;
        }
        public void btnDeleteMeal_Click(DetailProduct detailProduct)
        {
            if (wrp.Visibility == Visibility.Visible)
            {
                listS.Add(detailProduct);
                wrp.Visibility = Visibility.Collapsed;
            }
        }
    }

}
