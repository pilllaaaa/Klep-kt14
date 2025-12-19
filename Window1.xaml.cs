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
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }
        private int x;
        private int y;
        //int num;
        int oper = 0;
        //int chek = 1;

        private void Button_Click_plus(object sender, RoutedEventArgs e)
        {
            /* x = Convert.ToInt32(Calcubar.Text);
             num++;
             oper = oper * 10;*/
             x = Convert.ToInt32(Calcubar.Text);
             Calcubar.Text = Convert.ToString(0);
            oper = 0;
        }

        private void Button_Click_minus(object sender, RoutedEventArgs e)
        {
            /* x = Convert.ToInt32(Calcubar.Text);
             num++;
             oper = oper * 10 + 1;*/
            x = Convert.ToInt32(Calcubar.Text);
            Calcubar.Text = Convert.ToString(0);
            oper = 1;
        }

        private void Button_Click_Result(object sender, RoutedEventArgs e)
        {
            /* num++;
             for (int loop = 0; loop < num; loop++)
             {
                 int size = num;
                 for (int l = 0; l < num - chek; l++)
                 {
                     size = size / 10;
                 }

                 chek++;*/
            y = Convert.ToInt32(Calcubar.Text);
            if (oper == 0)
            {
                Calcubar.Text = Convert.ToString(x + y);
            }
            else
            {
                Calcubar.Text = Convert.ToString(x - y);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10 + 1);
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10 + 2);
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10 + 3);
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10 + 4);
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10 + 5);
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10 + 6);
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10 + 7);
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10 + 8);
        }

        private void Button_Click_9(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10 + 9);
        }

        private void Button_Click_0(object sender, RoutedEventArgs e)
        {
            Calcubar.Text = Convert.ToString(Convert.ToInt32(Calcubar.Text) * 10);
        }
    }
}