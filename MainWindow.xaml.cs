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
using Calculator.Models;

namespace Calculator;

public partial class MainWindow : Window
{
    private readonly CalculatorEngine engine = new CalculatorEngine();
    public MainWindow()
    {
        InitializeComponent();
    }

    // оновлює текст на дисплеї
    private void UpdateDisplay() => Display.Text = engine.DisplayText;

    // натискання на цифру 0-9 або літеру A-F
    private void Digit_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        engine.InputDigit(button.Content.ToString()!);
        UpdateDisplay();
    }

    // натискання на крапку
    private void Dot_Click(object sender, RoutedEventArgs e)
    {
        engine.InputDot();
        UpdateDisplay();
    }

    // натискання на ⌫
    private void Backspace_Click(object sender, RoutedEventArgs e)
    {
        engine.Backspace();
        UpdateDisplay();
    }

    // натискання на C
    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        engine.Clear();
        UpdateDisplay();
    }

    // натискання на +, -, x, ÷
    private void Operation_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        engine.SetOperation(button.Content.ToString()!);
        UpdateDisplay();
    }

    // натискання на =
    private void Equals_Click(object sender, RoutedEventArgs e)
    {
        engine.Calculate();
        UpdateDisplay();
    }

    // натискання на 1/x
    private void Reciprocal_Click(object sender, RoutedEventArgs e)
    {
        engine.Reciprocal();
        UpdateDisplay();
    }

    // натискання на ±
    private void Negate_Click(object sender, RoutedEventArgs e)
    {
        engine.Negate();
        UpdateDisplay();
    }
}