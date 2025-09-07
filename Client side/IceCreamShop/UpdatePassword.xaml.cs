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
    /// Interaction logic for UpdatePassword.xaml
    /// </summary>
    public partial class UpdatePassword2 : Page
    {


        public int counter = 0;
        public int cou = 0;
        public string NewPassword;
        public UpdatePassword2()
        {
            InitializeComponent();
        }
        private void okay_Click(object sender, RoutedEventArgs e)
        {
            if (passExist.Visibility == Visibility.Visible)
            {


                if (passExist.Text == Global.pass && passNew != null)//בודק האם הוקשה סיסמא קיימת וסיסמא חדשה ומעביר הלאה לאימות
                {
                    NewPassword = passNew.Text;
                    typePass.Content = "הקש סיסמא חדשה לאימות";
                    passNew.Text = null;
                    //exist.Content = null;
                    //passExist.Text = null;
                    //passExist.Background = null;
                    //passExist.BorderBrush = null;
                    exist.Visibility = Visibility.Collapsed;
                    passExist.Visibility = Visibility.Collapsed;
                }
                else
                {
                    if (passExist.Text == Global.pass && passNew == null)//במקרה שלא הוקשה סיסמא חדשה- מודיע זאת
                    {
                        txtMassage.Visibility = Visibility.Visible;
                        txtMassage.Text = "לא הוקשה סיסמא חדשה";
                    }
                    else
                    {
                        txtMassage.Visibility = Visibility.Collapsed;

                        if (passExist.Text == null && passNew.Text != NewPassword)//אם הסיסמא לאימות אינה נכונה
                        {
                            txtMassage.Visibility = Visibility.Collapsed;
                            if (passNew.Text != null && cou <= 2)//נותן לשנות עד 3 פעמים
                            {
                                txtMassage.Visibility = Visibility.Visible;
                                txtMassage.Text = "ישנה טעות בהכנסת הסיסמא לאימות, אנא נסה שוב";
                                passNew.Text = null;
                                cou++;

                            }
                            else
                            {
                                if (cou >= 2)//לאחר שעברו 3 נסיונות- מחזיר לדף הבית
                                {
                                    txtMassage.Text = "מצטערים, לא ניתן לשנות את הסיסמא. אנא נסה שוב בפעם אחרת";
                                    NavigationService nav = NavigationService.GetNavigationService(this);
                                    nav.Navigate(new Window2());
                                }
                                else//אם הקיש סיסמא לאימות נכונה
                                {

                                    Global.pass = NewPassword;
                                    passNew.Text = null;
                                    typePass.Content = null;
                                    passNew.Background = null;
                                    txtMassage.Visibility = Visibility.Visible;
                                    txtMassage.Text = "הסיסמא נקלטה בהצלחה";
                                    NavigationService nav = NavigationService.GetNavigationService(this);
                                    nav.Navigate(new Window2());
                                }
                            }
                        }
                        else
                        {
                            if (passExist.Text != Global.pass)//במקרה שהסיסמא הקיימת לא נכונה
                            {
                                txtMassage.Visibility = Visibility.Collapsed;
                                if (exist.Content == null && passNew.Text == NewPassword)//אם הקיש סיסמא לאימות נכונה
                                {
                                    Global.pass = NewPassword;
                                    passNew.Text = null;
                                    typePass.Content = null;
                                    passNew.Background = null;
                                    txtMassage.Text = "הסיסמא נקלטה בהצלחה";
                                    NavigationService nav = NavigationService.GetNavigationService(this);
                                    nav.Navigate(new Window2());
                                }
                                else
                                {
                                    if (passNew.Text != null && exist.Content != null && passExist.Text != Global.pass && counter <= 2)//נותן לשנות עד 3 פעמים
                                    {
                                        txtMassage.Visibility = Visibility.Visible;
                                        txtMassage.Text = "ישנה טעות בהכנסת הסיסמא הקיימת, אנא נסה שוב";
                                        passNew.Text = null;
                                        counter++;
                                    }
                                    else
                                    {
                                        if (counter >= 2)//לאחר שעברו 3 נסיונות- מחזיר לדף הבית
                                        {
                                            txtMassage.Text = "מצטערים, לא ניתן לשנות את הסיסמא. אנא נסה שוב בפעם אחרת";
                                            NavigationService nav = NavigationService.GetNavigationService(this);
                                            nav.Navigate(new Window2());
                                        }
                                        else//אם הקיש סיסמא לאימות נכונה
                                        {
                                            Global.pass = NewPassword;
                                            passNew.Text = null;
                                            typePass.Content = null;
                                            passNew.Background = null;
                                            txtMassage.Text = "הסיסמא נקלטה בהצלחה";
                                            NavigationService nav = NavigationService.GetNavigationService(this);
                                            nav.Navigate(new Window2());
                                        }
                                    }
                                }
                            }
                            else//אם הקיש סיסמא לאימות נכונה
                            {
                                Global.pass = NewPassword;
                                passNew.Text = null;
                                typePass.Content = null;
                                passNew.Background = null;
                                txtMassage.Text = "הסיסמא נקלטה בהצלחה";
                                NavigationService nav = NavigationService.GetNavigationService(this);
                                nav.Navigate(new Window2());
                            }
                        }
                    }
                }
            }
            else
            {
                txtMassage.Text = "הסיסמה שגויה";
                txtMassage.Visibility = Visibility.Visible;
            }
                //
        }
    }
}
