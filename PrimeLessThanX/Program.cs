int max;

do
{
    Console.Write("Jusqu'à quel nombre voulez-vous avoir les nombres premiers ? : ");
} while (!int.TryParse(Console.ReadLine(), out max) || max < 2);


List<int> primes = new List<int>();

for (int value = 2; value <= max; value++)
{
    int sqrt = (int)Math.Sqrt(value);

    bool isPrime = true;
    for (int index = 0; sqrt > 1 && primes[index] <= sqrt && isPrime; index++)
    {
        if (value % primes[index] == 0)
            isPrime = false;
    }

    if (isPrime)
    {
        Console.WriteLine($"{value} est premier!");
        primes.Add(value);
    }
}