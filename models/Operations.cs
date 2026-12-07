namespace Calculator.Models;

// базовий (абстрактний) клас для всіх операцій з двома числами
public abstract class Operation
{
    // символ операції, як на кнопці
    public abstract string Symbol { get; }

    // виконує операцію над двома числами
    public abstract double Apply(double a, double b);
    public static Operation FromSymbol(string symbol) => symbol switch
    {
        "+" => new Add(),
        "-" => new Subtract(),
        "x" => new Multiply(),
        "÷" => new Divide(),
        _ => throw new ArgumentException("невідома операція: " + symbol)
    };
}

public class Add : Operation
{
    public override string Symbol => "+";
    public override double Apply(double a, double b) => a + b;
}

public class Subtract : Operation
{
    public override string Symbol => "-";
    public override double Apply(double a, double b) => a - b;
}

public class Multiply : Operation
{
    public override string Symbol => "x";
    public override double Apply(double a, double b) => a * b;
}

public class Divide : Operation
{
    public override string Symbol => "÷";
    public override double Apply(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException();
        return a / b;
    }
}