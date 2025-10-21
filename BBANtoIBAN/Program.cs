string validAccount = "000000019295";
string invalidAccount = "000000019293";
string validAccount2 = "000000019497";


string account = validAccount;
long tenFirst = long.Parse(account.Substring(0, 10));
int lastTwo = int.Parse(account.Substring(10, 2));
int modulo = (int)(tenFirst % 97);

if(lastTwo != (modulo == 0 ? 97 : modulo))
{
    Console.WriteLine("BBAN non valide");
    return;
}

//iban account est "{account}BE00",
//ensuite remplacer les lettres B et E en leur valeur numérique de la base 36
// 0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ

string base36 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
Console.WriteLine(base36.Length);


//string ibanAccount = $"{account}111400";
string ibanAccount = $"{account}{base36.IndexOf('B')}{base36.IndexOf('E')}00";
Console.WriteLine($"Compte IBAN Temporaire : {ibanAccount}");

int suffixe = (int)(98 - (long.Parse(ibanAccount) % 97));
ibanAccount = $"BE{suffixe}{account}";

Console.WriteLine(ibanAccount);
