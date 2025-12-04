Console.WriteLine("Hur många påsar ska kastas? [Minst 1]");

string antalpåsar = Console.ReadLine();
int antal;
bool resultat = int.TryParse(antalpåsar, out antal);
int upoäng = 0;
int bpoäng = 1;
int hpoäng = 5;
int summa = bpoäng + hpoäng + upoäng;

int r = Random.Shared.Next(15);



for (int i = 0; i < antal; i++)
{
    Console.WriteLine("Kastar påse...");
    if (r<1)
    {
        Console.WriteLine("påsen missar!" + " " + "+" + " " + upoäng);
    }
    if (r < 5)
    {
        Console.WriteLine("påsen träffar brädan" + " " + "+" + " " + bpoäng);
    }
    if (r < 10)
    {
        Console.WriteLine("påsen träffar Hålet!" + " " + "+" + " " + hpoäng);
    }
    
    
}
    Console.WriteLine("Du fick totalt" + " " + summa + " " + "poäng");
    Console.WriteLine("Tryck enter för att avsluta");
if (antal < 0)
{
    Console.WriteLine("Måste vara ett nummeru");
}


Console.ReadLine();