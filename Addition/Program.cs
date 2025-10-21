using System.Text.RegularExpressions;

const string PATTERN = @"^\d+$";

string n1, n2;

do
{
    Console.Write("Entrer le premier nombre : ");
    n1 = Console.ReadLine()!;
} while (!Regex.IsMatch(n1, PATTERN));

do
{
    Console.Write("Entrer le second nombre : ");
    n2 = Console.ReadLine()!;
} while (!Regex.IsMatch(n2, PATTERN));


int loopCount = n1.Length > n2.Length ? n1.Length : n2.Length;
Stack<int> stackN1 = new Stack<int>();
Stack<int> stackN2 = new Stack<int>();

foreach(char c in n1)
{
    stackN1.Push(c - 48);
}

foreach (char c in n2)
{
    stackN2.Push(c - 48);
}

string result = string.Empty;
int report = 0;

for (int i = 0; i < loopCount; i++)
{
    int chiffre1 = stackN1.Count > 0 ? stackN1.Pop() : 0;
    int chiffre2 = stackN2.Count > 0 ? stackN2.Pop() : 0;

    int addition = chiffre1 + chiffre2 + report;
    result = $"{addition % 10}{result}";
    report = addition / 10;
}

if(report != 0)
{
    result = $"{report}{result}";
}

Console.WriteLine(result);