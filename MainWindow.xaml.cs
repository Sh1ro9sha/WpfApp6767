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

namespace WpfApp67
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string currentNumber = "";
        private string previousNumber = "";
        private string operation = "";
        private bool isNewOperation = true;
        public MainWindow()
        {
            InitializeComponent();
            DisplayTextBox.Text = "0";
        }
        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string number = button.Tag.ToString();

            if (isNewOperation)
            {
                DisplayTextBox.Text = "";
                isNewOperation = false;
            }

        }
        private void Calculator()
        {
            if (!string.IsNullOrEmpty(previousNumber) && !string.IsNullOrEmpty(currentNumber))
            {
                double num1 = Convert.ToDouble(previousNumber);
                double num2 = Convert.ToDouble(currentNumber);
                double result = 0;

                switch (operation)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 != 0)
                            result = num1 / num2;
                        else
                        {
                            MessageBox.Show("Деление на ноль невозможно!");
                            return;
                        }
                        break;
                }

                DisplayTextBox.Text = result.ToString();
                currentNumber = result.ToString();
                previousNumber = "";
                isNewOperation = true;
            }
        }
    }
}
