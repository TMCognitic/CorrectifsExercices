Celsius celsius = new Celsius() { Temperature = 30 };

Fahrenheit fahrenheit = celsius.Convert();

Console.WriteLine($"{celsius.Temperature}°c => {fahrenheit.Temperature}°f");
Console.WriteLine($"{fahrenheit.Temperature}°f => {fahrenheit.Convert().Temperature}°c");

class Celsius
{
    public double Temperature;

    public Fahrenheit Convert()
    {
        return new Fahrenheit() { Temperature = (Temperature * 1.8) + 32 };
    }
}

class Fahrenheit
{
    public double Temperature;

    public Celsius Convert()
    {
        return new Celsius() { Temperature = (Temperature - 32) / 1.8 };
    }
}