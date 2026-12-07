namespace Calculator.Models;

// основна логіка калькулятора: зберігає введене число і виконує дії
public class CalculatorEngine
{
    private const int MaxLength = 15;
    private const string ErrorText = "Error";

    private string input = "0";
    private double storedValue = 0;
    private Operation? pendingOperation = null;

    private bool startNewInput = false;
    private bool operationJustSet = false;
    private bool hasError = false;

    public NumberBase Base { get; private set; } = NumberBase.Dec;

    // текст, який треба показати на дисплеї
    public string DisplayText => input;

    // поточне число з дисплея
    private double CurrentValue => BaseConverter.FromText(input, Base);

    // додає цифру в кінець числа
    public void InputDigit(string digit)
    {
        if (!IsDigitAllowed(digit))
            return;

        PrepareInput();
        if (input == "0")
            input = digit;
        else if (input.Length < MaxLength)
            input += digit;
    }

    // додає десяткову крапку, якщо її ще немає
    public void InputDot()
    {
        if (Base != NumberBase.Dec)
            return;

        PrepareInput();
        if (!input.Contains('.'))
            input += ".";
    }

    // видаляє останній введений символ
    public void Backspace()
    {
        if (startNewInput || hasError)
            return;

        input = input.Length > 1 ? input.Substring(0, input.Length - 1) : "0";
        if (input == "-" || input == "-0")
            input = "0";
    }

    // стирає все і починає заново
    public void Clear()
    {
        input = "0";
        storedValue = 0;
        pendingOperation = null;
        startNewInput = false;
        operationJustSet = false;
        hasError = false;
    }

    // запам'ятовує операцію. якщо попередня ще не виконана, спочатку виконує її
    public void SetOperation(string symbol)
    {
        if (pendingOperation != null && !operationJustSet)
            Calculate();

        if (hasError)
            return;

        storedValue = CurrentValue;
        pendingOperation = Operation.FromSymbol(symbol);
        startNewInput = true;
        operationJustSet = true;
    }

    // виконує відкладену операцію (кнопка =)
    public void Calculate()
    {
        if (pendingOperation == null || hasError)
            return;

        try
        {
            double result = pendingOperation.Apply(storedValue, CurrentValue);
            ShowResult(result);
        }
        catch (DivideByZeroException)
        {
            ShowError();
        }

        pendingOperation = null;
    }

    // обчислює 1/x для поточного числа
    public void Reciprocal()
    {
        if (hasError)
            return;

        double value = CurrentValue;
        if (value == 0)
        {
            ShowError();
            return;
        }

        ShowResult(1 / value);
        operationJustSet = false;
    }

    // змінює знак поточного числа
    public void Negate()
    {
        if (hasError || CurrentValue == 0)
            return;

        input = input.StartsWith("-") ? input.Substring(1) : "-" + input;
        operationJustSet = false;
    }

    // перемикає систему числення, поточне число переводиться в нову систему
    public void ChangeBase(NumberBase newBase)
    {
        if (hasError)
            Clear();

        double value = CurrentValue;
        Base = newBase;

        if (!CanDisplay(value))
        {
            ShowError();
            return;
        }

        input = BaseConverter.ToText(value, Base);
    }

    // готує дисплей до вводу: скидає помилку і починає нове число, якщо треба
    private void PrepareInput()
    {
        if (hasError)
            Clear();

        if (startNewInput)
        {
            input = "0";
            startNewInput = false;
        }

        operationJustSet = false;
    }

    // перевіряє, чи можна ввести таку цифру в поточній системі числення
    private bool IsDigitAllowed(string digit) => Convert.ToInt32(digit, 16) < (int)Base;

    // перевіряє, чи можна показати число в поточній системі числення
    private bool CanDisplay(double value) =>
        !double.IsInfinity(value) && !double.IsNaN(value) &&
        (Base == NumberBase.Dec || Math.Abs(value) < long.MaxValue);

    // показує результат обчислення на дисплеї
    private void ShowResult(double value)
    {
        if (!CanDisplay(value))
        {
            ShowError();
            return;
        }

        input = BaseConverter.ToText(value, Base);
        startNewInput = true;
    }

    // показує помилку, після неї можна тільки почати заново
    private void ShowError()
    {
        input = ErrorText;
        hasError = true;
        pendingOperation = null;
    }
}