string[] spel = { "Fortnite", "Minecraft", "Batman Arkham Knight", "Rocket League" };

List<int> betyg = new List<int>(); 

for (int i = 0; i < spel.Length; i++)
{
    int svar;
    bool giltigt = false;

    while (!giltigt)
    {
        Console.WriteLine("Vilket betyg ger du " + spel[i] + " ?");

        string input = Console.ReadLine();

        if (int.TryParse(input, out svar) && svar >= 0)
        {
            giltigt = true;
            betyg.Add(svar);
        }
        else
        {
            Console.WriteLine("Inte ett godkänt tal. Försök igen.\n");
        }
    }
}

Console.WriteLine("\nDina betyg:");
for (int i = 0; i < spel.Length; i++)
{
    Console.WriteLine($"{spel[i]}: {betyg[i]}");
}


double medel = betyg.Average();
Console.WriteLine($"\nMedelvärde av alla betyg: {medel:F1}");

Console.ReadLine();