using Tutorial3_part2;

Console.Write("Enter first number: ");
if (!double.TryParse(Console.ReadLine(), out double a))
{
    Console.WriteLine("Invalid number");
    return;
}


Console.Write("Enter second number: ");
if (!double.TryParse(Console.ReadLine(), out double b))
{
    Console.WriteLine("Invalid number");
    return;
}


Console.Write("Enter operator(+, -, *, /): ");
string? input = Console.ReadLine();

if (string.IsNullOrEmpty(input) || input.Length != 1 || !"+-*/".Contains(input[0]))
{
    Console.WriteLine("Invalid operation.");
    return;
}

char op = input[0];
Console.WriteLine();

try
{
    Calculator calc = new Calculator(a, b, op);
    Console.WriteLine($"Result: {calc}");
}
catch (Exception e)
{
    Console.WriteLine($"Error: {e.Message}");
}

