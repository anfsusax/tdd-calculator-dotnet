namespace TddCalculator;

public sealed class Calculator
{
    private readonly List<string> _history = new();

    public IReadOnlyList<string> History => _history.AsReadOnly();

    public decimal Add(decimal left, decimal right)
    {
        return Record("Add", left, right, left + right);
    }

    public decimal Subtract(decimal left, decimal right)
    {
        return Record("Subtract", left, right, left - right);
    }

    public decimal Multiply(decimal left, decimal right)
    {
        return Record("Multiply", left, right, left * right);
    }

    public decimal Divide(decimal left, decimal right)
    {
        if (right == 0)
        {
            throw new DivideByZeroException("The divisor cannot be zero.");
        }

        return Record("Divide", left, right, left / right);
    }

    public decimal Percentage(decimal value, decimal percent)
    {
        return Record("Percentage", value, percent, value * percent / 100);
    }

    public void ClearHistory()
    {
        _history.Clear();
    }

    private decimal Record(string operation, decimal left, decimal right, decimal result)
    {
        _history.Add($"{operation}: {left} {GetSymbol(operation)} {right} = {result}");
        return result;
    }

    private static string GetSymbol(string operation)
    {
        return operation switch
        {
            "Add" => "+",
            "Subtract" => "-",
            "Multiply" => "*",
            "Divide" => "/",
            "Percentage" => "%",
            _ => "?"
        };
    }
}
