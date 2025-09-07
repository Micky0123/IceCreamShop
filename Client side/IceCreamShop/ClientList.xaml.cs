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

namespace IceCreamShop
{
    /// <summary>
    /// Interaction logic for ClientList.xaml
    /// </summary>
    public partial class ClientList : Page
    {

        public ClientList()
        {
            InitializeComponent();
        }

        private void payment_Click(object sender, RoutedEventArgs e)
        {
            //שלב ראשון - יצירת ליסט מסוג מנה בהזמנה מחוץ לכל הפונקציות עדיין בתוך הקלאס.
            //בלחיצה על פריט מסוים - פונקציה שמוסיפה את הפריט ללליסט

            //הצגה בסטאק את מה שיש בליסט
            //מעבר בפור על כל מה שיש בליסט - 
            //foreach (var item in collection)
            //{ 
            //    StackPanel s = new StackPanel();
            //    Image g = new Image();
            //    TextBox t = new TextBox();
            //    t.Text= item.Name;
            //    s.Children.Add(t);
            //    s.Children.Add(g);

                
            //sal.Children.Add(s);

            }
           
        }
    }

