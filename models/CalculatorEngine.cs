namespace Calculator.Models;

// основна логіка калькулятора: зберігає введене число і виконує дії
public class CalculatorEngine
{
    private const int MaxLength = 16;

    private string input = "0";
    private bool startNewInput = false;

    private double storedValue = 0;
    private Operation? pendingOperation = null;
    private bool hasError = false;

    public NumberBase Base { get; private set; } = NumberBase.Dec;

    // текст, який треба показати на дисплеї
    public string DisplayText => input;

    // поточне число з дисплея
    private double CurrentValue => BaseConverter.FromText(input, Base);

    // показує результат обчислення на дисплеї
    private void ShowResult(double value)
    {
        input = BaseConverter.ToText(value, Base);
        startNewInput = true;
    }

    // показує помилку, після неї можна тільки почати заново
    private void ShowError()
    {
        input = "Error";
        hasError = true;
        pendingOperation = null;
    }

    // запам'ятовує операцію. якщо попередня ще не виконана, спочатку виконує її
    public void SetOperation(string symbol)
    {
        if (pendingOperation != null && !startNewInput)
            Calculate();

        if (hasError)
            return;

        storedValue = CurrentValue;
        pendingOperation = Operation.FromSymbol(symbol);
        startNewInput = true;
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

    // додає цифру в кінець числа
    public void InputDigit(string digit)
    {
        if (hasError)
            Clear();

        if (startNewInput || input == "0")
        {
            input = digit;
            startNewInput = false;
        }
        else if (input.Length < MaxLength)
        {
            input += digit;
        }
    }

    // додає десяткову крапку, якщо її ще немає
    public void InputDot()
    {
        if (hasError)
            Clear();

        if (startNewInput)
        {
            input = "0";
            startNewInput = false;
        }

        if (!input.Contains('.'))
            input += ".";
    }

    // видаляє останній введений символ
    public void Backspace()
    {
        if (startNewInput || hasError)
            return;

        input = input.Length > 1 ? input.Substring(0, input.Length - 1) : "0";
        if (input == "-")
            input = "0";
    }

    // стирає все і починає заново
    public void Clear()
    {
        input = "0";
        storedValue = 0;
        pendingOperation = null;
        startNewInput = false;
        hasError = false;
    }
}