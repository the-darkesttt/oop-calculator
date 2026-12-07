namespace Calculator.Models;

// основна логіка калькулятора: зберігає введене число і виконує дії
public class CalculatorEngine
{
    private const int MaxLength = 16;

    private string input = "0";
    private bool startNewInput = false;

    // текст, який треба показати на дисплеї
    public string DisplayText => input;

    // додає цифру в кінець числа
    public void InputDigit(string digit)
    {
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
        if (startNewInput)
            return;

        input = input.Length > 1 ? input.Substring(0, input.Length - 1) : "0";
        if (input == "-")
            input = "0";
    }

    // стирає все і починає заново
    public void Clear()
    {
        input = "0";
        startNewInput = false;
    }
}