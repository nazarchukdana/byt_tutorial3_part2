namespace Tutorial3_part2;

public class Calculator
{
    private double A { get; set; }
    private double B { get; set; }
    private char Operator { get; set; }

    public Calculator(double a, double b, char oper)
    {
        A = a;
        B = b;
        Operator = oper;
    }

    public double Calculate()
    {
        return Operator switch
        {
            '+' => A + B,
            '-' => A - B,
            '*' => A * B,
            '/' => B != 0 ? A / B : throw new DivideByZeroException("Cannot divide by zero"),
            _ => throw new InvalidOperationException($"Operator {Operator} is not supported")
        };
    }

    public override string ToString()
    {
        return $"{A} {Operator} {B} = {Calculate()}";
    }
}