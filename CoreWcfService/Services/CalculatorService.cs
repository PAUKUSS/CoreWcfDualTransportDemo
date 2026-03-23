using Contracts;

namespace CoreWcfService.Services;

public class CalculatorService : ICalculatorService
{
    public int Add(int a, int b)
    {
        Console.WriteLine($"[SERVICE] Add({a}, {b})");
        return a + b;
    }

    public string Echo(string text)
    {
        Console.WriteLine($"[SERVICE] Echo(\"{text}\")");
        return $"Сервис ответил: {text}";
    }
}