// See https://aka.ms/new-console-template for more information
Console.Write("Veuillez encoder une année : ");
int annee;

if(!int.TryParse(Console.ReadLine(), out annee))
{
    Console.WriteLine("Le format de données est invalide...");
    return;
}

Console.WriteLine($"{annee} est {((annee % 4 is 0 && annee % 100 is not 0) || annee % 400 is 0 ? "bissextile" : "tout sauf bissextile")}");
Console.WriteLine($"{annee} est {(DateTime.IsLeapYear(annee) ? "bissextile" : "tout sauf bissextile")}");
