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

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        
        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            double n1 = double.Parse(num1.Text);
            double n2 = double.Parse(num2.Text);
            string option = radio.Tag.ToString();
            switch (option)
            {
                case "add":
                    answer.Text = (n1 + n2).ToString();
                    break;
                case "sub":
                    answer.Text = (n1 - n2).ToString();
                    break;
                case "mul":
                    answer.Text = (n1 * n2).ToString();
                    break;
                case "div":
                    if (n2 == 0)
                    {
                        MessageBox.Show("Sorry, I can't deivide by zero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    answer.Text = (n1 / n2).ToString();
                    break;
                case "din":
                    if (n2 == 0)
                    {
                        MessageBox.Show("Sorry, I can't deivide by zero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    answer.Text = (Math.Floor(n1 / n2)).ToString();
                    break;
                case "mod":
                    if (n2 == 0)
                    {
                        MessageBox.Show("Sorry, I can't deivide by zero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    answer.Text = (n1 % n2).ToString();
                    break;
                case "avg":
                    answer.Text = ((n1+n2)/2).ToString();
                    break;
                case "pow":
                    answer.Text = (Math.Pow(n1, n2)).ToString();
                    break;
                default:
                    break;
            }
        }
    }
}
