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
        UpdateDigitButtons();
        UpdateModeButtons();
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

    // натискання на DEC, BIN або HEX
    private void Mode_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var newBase = Enum.Parse<NumberBase>(button.Content.ToString()!, true);
        engine.ChangeBase(newBase);

        UpdateDisplay();
        UpdateDigitButtons();
        UpdateModeButtons();
    }

    // вмикає тільки ті кнопки, які можна використовувати в поточному режимі
    private void UpdateDigitButtons()
    {
        bool isBin = engine.Base == NumberBase.Bin;
        bool isHex = engine.Base == NumberBase.Hex;

        foreach (var button in new[] { Btn2, Btn3, Btn4, Btn5, Btn6, Btn7, Btn8, Btn9 })
            button.IsEnabled = !isBin;

        foreach (var button in new[] { BtnA, BtnB, BtnC, BtnD, BtnE, BtnF })
            button.IsEnabled = isHex;

        BtnDot.IsEnabled = engine.Base == NumberBase.Dec;
    }

    // підсвічує кнопку поточного режиму
    private void UpdateModeButtons()
    {
        var accent = (Style)FindResource("AccentButton");
        var dark = (Style)FindResource("DarkButton");

        BtnDec.Style = engine.Base == NumberBase.Dec ? accent : dark;
        BtnBin.Style = engine.Base == NumberBase.Bin ? accent : dark;
        BtnHex.Style = engine.Base == NumberBase.Hex ? accent : dark;
    }

    // визначає, яка цифра відповідає натиснутій клавіші
    private static string? KeyToDigit(Key key)
    {
        if (key >= Key.D0 && key <= Key.D9)
            return (key - Key.D0).ToString();
        if (key >= Key.NumPad0 && key <= Key.NumPad9)
            return (key - Key.NumPad0).ToString();
        if (key >= Key.A && key <= Key.F)
            return key.ToString();
        return null;
    }

    // обробка натискань клавіатури
    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        bool shift = Keyboard.Modifiers == ModifierKeys.Shift;

        if (shift && e.Key == Key.OemPlus) engine.SetOperation("+");
        else if (shift && e.Key == Key.D8) engine.SetOperation("x");
        else if (e.Key == Key.Add) engine.SetOperation("+");
        else if (e.Key is Key.Subtract or Key.OemMinus) engine.SetOperation("-");
        else if (e.Key == Key.Multiply) engine.SetOperation("x");
        else if (e.Key is Key.Divide or Key.OemQuestion) engine.SetOperation("÷");
        else if (e.Key is Key.Enter or Key.OemPlus) engine.Calculate();
        else if (e.Key is Key.Decimal or Key.OemPeriod) engine.InputDot();
        else if (e.Key == Key.Back) engine.Backspace();
        else if (e.Key is Key.Escape or Key.Delete) engine.Clear();
        else if (e.Key == Key.R) engine.Reciprocal();
        else if (e.Key == Key.F9) engine.Negate();
        else if (KeyToDigit(e.Key) is string digit) engine.InputDigit(digit);
        else return;

        UpdateDisplay();
        e.Handled = true;
    }
}