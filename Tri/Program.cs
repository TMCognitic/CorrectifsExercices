int size;

do
{
    Console.Write("Quelle taille de tableau voulez-vous ? : ");
} while (!int.TryParse(Console.ReadLine(), out size) || size < 10);

int[] tableau = new int[size];

for (int i = 0; i < tableau.Length; i++)
{
    tableau[i] = Random.Shared.Next();
}

Console.WriteLine("Tableau non trié : ");
foreach(int i in tableau)
{
    Console.WriteLine(i);
}
Console.WriteLine(new string('-', 40));

for (int indice1 = 0; indice1 < tableau.Length -1; indice1++)
{
    for (int indice2 = indice1 + 1; indice2 < tableau.Length; indice2++)
    {
        if (tableau[indice2] < tableau[indice1])
        {
            int temp = tableau[indice2];
            tableau[indice2] = tableau[indice1];
            tableau[indice1] = temp;
        }
    }
}

Console.WriteLine("Tableau trié : ");
foreach (int i in tableau)
{
    Console.WriteLine(i);
}