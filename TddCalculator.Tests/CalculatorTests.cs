using TddCalculator;

namespace TddCalculator.Tests;

public class CalculatorTests
{
    [Theory]
    [InlineData(10, 5, 15)]
    [InlineData(-10, 5, -5)]
    [InlineData(0, 0, 0)]
    public void Add_ReturnsSum(decimal left, decimal right, decimal expected)
    {
        var calculator = new Calculator();

        var result = calculator.Add(left, right);

        Assert.Equal(expected, result);
        Assert.Contains("+", calculator.History.Single());
    }

    [Fact]
    public void Subtract_ReturnsDifference()
    {
        var calculator = new Calculator();

        Assert.Equal(5, calculator.Subtract(12, 7));
        Assert.Contains("-", calculator.History.Single());
    }

    [Fact]
    public void Multiply_ReturnsProduct()
    {
        var calculator = new Calculator();

        Assert.Equal(21, calculator.Multiply(3, 7));
        Assert.Contains("*", calculator.History.Single());
    }

    [Fact]
    public void Divide_ReturnsQuotient()
    {
        var calculator = new Calculator();

        Assert.Equal(4, calculator.Divide(20, 5));
        Assert.Contains("/", calculator.History.Single());
    }

    [Fact]
    public void Divide_ByZero_ThrowsException()
    {
        var calculator = new Calculator();

        var exception = Assert.Throws<DivideByZeroException>(() => calculator.Divide(10, 0));

        Assert.Equal("The divisor cannot be zero.", exception.Message);
        Assert.Empty(calculator.History);
    }

    [Fact]
    public void Percentage_ReturnsCalculatedPercentage()
    {
        var calculator = new Calculator();

        Assert.Equal(25, calculator.Percentage(200, 12.5m));
        Assert.Contains("%", calculator.History.Single());
    }

    [Fact]
    public void ClearHistory_RemovesOperations()
    {
        var calculator = new Calculator();
        calculator.Add(1, 2);

        calculator.ClearHistory();

        Assert.Empty(calculator.History);
    }

    [Fact]
    public void History_IsReadOnlySnapshot()
    {
        var calculator = new Calculator();
        calculator.Add(1, 2);

        var history = calculator.History;

        Assert.True(history is IReadOnlyList<string>);
        Assert.Throws<NotSupportedException>(() => ((IList<string>)history).Add("not allowed"));
    }
}
