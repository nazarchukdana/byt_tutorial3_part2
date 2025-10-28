using Tutorial3_part2;

namespace Tutorial3_part2_tests;

public class Tests
{

    [Test]
    public void Addition_ReturnsCorrectResult()
    {
        var calc = new Calculator(5, 3, '+');
        Assert.That(calc.Calculate(), Is.EqualTo(8));
    }

    [Test]
    public void Subtraction_ReturnsCorrectResult()
    {
        var calc = new Calculator(5, 3, '-');
        Assert.That(calc.Calculate(), Is.EqualTo(2));
    }

    [Test]
    public void Multiplication_ReturnsCorrectResult()
    {
        var calc = new Calculator(5, 3, '*');
        Assert.That(calc.Calculate(), Is.EqualTo(15));
    }

    [Test]
    public void Division_ReturnsCorrectResult()
    {
        var calc = new Calculator(6, 3, '/');
        Assert.That(calc.Calculate(), Is.EqualTo(2));
    }

    [Test]
    public void DivisionByZero_ThrowsDivideByZeroException()
    {
        var calc = new Calculator(5, 0, '/');
        Assert.Throws<DivideByZeroException>(() => calc.Calculate());
    }

    [Test]
    public void InvalidOperation_ThrowsInvalidOperationException()
    {
        var calc = new Calculator(5, 3, '^');
        Assert.Throws<InvalidOperationException>(() => calc.Calculate());
    }

    [Test]
    public void ToString_ReturnsCorrectFormat()
    {
        var calc = new Calculator(5, 3, '+');
        Assert.That(calc.ToString(), Is.EqualTo("5 + 3 = 8"));
    }
}