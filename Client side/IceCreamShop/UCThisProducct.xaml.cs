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
    /// Interaction logic for UCThisMeal.xaml
    /// </summary>
    public partial class UCThisProducct : UserControl
    {
        DetailProduct detailProduct;
        public UCThisProducct(DetailProduct detailProduct1, int x)
        {
            InitializeComponent();
            this.detailProduct = detailProduct1;
            this.DataContext = detailProduct;

            if (x == 1)
            {
                a.Visibility = Visibility.Visible;
            }
            else
            {
                if (x == 2)
                {
                    b.Visibility = Visibility.Visible;
                    price.Text = (detailProduct.ProductCode.Price * detailProduct.Amount).ToString();
                }
                else
                {
                    c.Visibility = Visibility.Visible;
                    sum.Text = (detailProduct.Amount).ToString();
                }
            }

        }
    }
}

