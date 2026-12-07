namespace Calculator.Models;

// базовий (абстрактний) клас для всіх операцій з двома числами
public abstract class Operation
{
    // всі доступні операції, по одному об'єкту кожної
    private static readonly Operation[] all = { new Add(), new Subtract(), new Multiply(), new Divide() };

    // символ операції, як на кнопці
    public abstract string Symbol { get; }

    // виконує операцію над двома числами
    public abstract double Apply(double a, double b);

    // знаходить операцію за символом з кнопки
    public static Operation FromSymbol(string symbol) =>
        all.FirstOrDefault(op => op.Symbol == symbol)
        ?? throw new ArgumentException("невідома операція: " + symbol);
}

// додавання
public class Add : Operation
{
    public override string Symbol => "+";
    public override double Apply(double a, double b) => a + b;
}

// віднімання
public class Subtract : Operation
{
    public override string Symbol => "-";
    public override double Apply(double a, double b) => a - b;
}

// множення
public class Multiply : Operation
{
    public override string Symbol => "x";
    public override double Apply(double a, double b) => a * b;
}

// ділення, на нуль ділити не можна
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