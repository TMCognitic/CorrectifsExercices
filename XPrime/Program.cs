int number;

do
{
    Console.Write("Combien de nombres premiers voulez-vous ? : ");
} while (!int.TryParse(Console.ReadLine(), out number) || number < 2);


List<int> primes = new List<int>();

for (int value = 2, count = 0; count < number; value++)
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
        count++;
    }
}


