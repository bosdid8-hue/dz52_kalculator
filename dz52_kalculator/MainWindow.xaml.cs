using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace dz52_kalculator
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
        private void OperationButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            string op = button.Tag.ToString();

            try
            {
                double result = 0;

                if (double.TryParse(Operand1Box.Text, out double op1))
                {
                    switch (op)
                    {
                        case "sin":
                            result = Math.Sin(op1);
                            break;
                        case "!":
                            if (op1 < 0 || op1 != Math.Floor(op1) || op1 > 170) // 170! ≈ max double
                                throw new ArgumentException("Некорректное значение для факториала");
                            result = Factorial((int)op1);
                            break;
                        default:
                            if (!double.TryParse(Operand2Box.Text, out double op2))
                                throw new FormatException("Некорректный операнд 2");

                            switch (op)
                            {
                                case "+": result = op1 + op2; break;
                                case "-": result = op1 - op2; break;
                                case "*": result = op1 * op2; break;
                                case "/":
                                    if (op2 == 0) throw new DivideByZeroException();
                                    result = op1 / op2;
                                    break;
                                case "^": result = Math.Pow(op1, op2); break;
                                case "%":
                                    if (op2 == 0) throw new DivideByZeroException();
                                    result = op1 % op2;
                                    break;
                                default: throw new NotSupportedException();
                            }
                            break;
                    }
                }
                else
                {
                    throw new FormatException("Некорректный операнд 1");
                }

                ResultBox.Text = result.ToString("G15");
            }
            catch (Exception ex)
            {
                ResultBox.Text = "Ошибка: " + ex.Message;
            }
        }

        private double Factorial(int n)
        {
            if (n <= 1) return 1;
            double f = 1;
            for (int i = 2; i <= n; i++)
                f *= i;
            return f;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            Operand1Box.Text = "0";
            Operand2Box.Text = "0";
            ResultBox.Text = "0";
        }
    }
}
