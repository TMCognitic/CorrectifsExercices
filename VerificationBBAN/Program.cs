string validAccount = "000000019295";
string invalidAccount = "000000019293";
string validAccount2 = "000000019497";


string account = validAccount;
long tenFirst = long.Parse(account.Substring(0, 10));
int lastTwo = int.Parse(account.Substring(10, 2));
int modulo = (int)(tenFirst % 97);

Console.WriteLine((lastTwo == (modulo == 0 ? 97 : modulo)) ? "Valide" : "Non valide");