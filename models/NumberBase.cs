using System.Globalization;

namespace Calculator.Models;

// режими роботи калькулятора, значення = основа системи числення
public enum NumberBase
{
    Dec = 10,
    Bin = 2,
    Hex = 16
}

// переведення чисел між десятковою, двійковою та шістнадцятковою системами
public static class BaseConverter
{
    // перетворює число на текст для дисплея у вибраній системі числення
    public static string ToText(double value, NumberBase numberBase)
    {
        if (numberBase == NumberBase.Dec)
            return value.ToString("G15", CultureInfo.InvariantCulture);

        long whole = (long)value;
        string digits = Convert.ToString(Math.Abs(whole), (int)numberBase).ToUpper();
        return whole < 0 ? "-" + digits : digits;
    }

    // перетворює текст з дисплея назад на число
    public static double FromText(string text, NumberBase numberBase)
    {
        if (numberBase == NumberBase.Dec)
            return double.Parse(text, CultureInfo.InvariantCulture);

        bool negative = text.StartsWith("-");
        string digits = negative ? text.Substring(1) : text;
        long whole = Convert.ToInt64(digits, (int)numberBase);
        return negative ? -whole : whole;
    }
}