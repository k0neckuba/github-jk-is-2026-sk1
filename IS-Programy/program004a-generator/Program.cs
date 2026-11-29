string again = "a";

// Řídící cyklus programu
// ToLower() převede vstup na malá písmena, takže program pokračuje při zadání "a" i "A"
// Jakýkoli jiný vstup program ukončí
while(again.ToLower() == "a")
{
    // Vymazání konzole
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("*************************************************");
    Console.WriteLine("******* Generátor pseudonáhodných čísel *********");
    Console.WriteLine("*************************************************");
    Console.WriteLine("**************** Jakub Konečný ******************");
    Console.WriteLine("*************************************************");
    Console.WriteLine();
    Console.WriteLine();

    // Načtení počtu čísel
    Console.Write("Zadejte počet čísel (celé kladné číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0) {
        Console.Write("Nezadali jste celé kladné číslo. Zadejte počet znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int dm;
    while(!int.TryParse(Console.ReadLine(), out dm) || dm == int.MaxValue) {
        Console.Write("Nezadali jste platné celé číslo. Zadejte dolní mez znovu: ");
    }

    // Načtení horní meze
    // Horní mez musí být menší než int.MaxValue, protože k ní při generování přičítáme 1
    Console.Write("Zadejte horní mez (celé číslo): ");
    int hm;
    while(!int.TryParse(Console.ReadLine(), out hm) || hm < dm || hm == int.MaxValue) {
        Console.Write($"Nezadali jste celé číslo větší nebo rovno {dm}. Zadejte horní mez znovu: ");
    }

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {dm}; Horní mez: {hm};");
    Console.WriteLine("=============================");
    Console.WriteLine();

    // Deklarace pole
    int[] pole = new int[n];

    // Generátor pseudonáhodných čísel
    Random rnd = new Random();

    // Naplnění pole a výpis čísel
    Console.WriteLine("Vygenerovaná čísla:");
    for (int i = 0; i < n; i++)
    {
        // Horní mez metody Next se do výsledku nezahrnuje, proto hm + 1
        pole[i] = rnd.Next(dm, hm + 1);
        Console.Write($"{pole[i]}; ");
    }

    // Počet kladných, záporných a nulových čísel
    int kladna = 0;
    int zaporna = 0;
    int nuly = 0;

    // Počet sudých a lichých čísel
    int suda = 0;
    int licha = 0;

    foreach (int cislo in pole)
    {
        if (cislo > 0)
        {
            kladna++;
        }
        else if (cislo < 0)
        {
            zaporna++;
        }
        else
        {
            nuly++;
        }

        // Nula je sudé číslo
        if (cislo % 2 == 0)
        {
            suda++;
        }
        else
        {
            licha++;
        }
    }

    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Počet kladných čísel: {kladna}");
    Console.WriteLine($"Počet záporných čísel: {zaporna}");
    Console.WriteLine($"Počet nul: {nuly}");
    Console.WriteLine("-----------------------------");
    Console.WriteLine($"Počet sudých čísel: {suda}");
    Console.WriteLine($"Počet lichých čísel: {licha}");
    Console.WriteLine("=============================");

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
