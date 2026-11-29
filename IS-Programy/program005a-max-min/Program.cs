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
    Console.WriteLine("******* Maximum, minimum a přesýpací hodiny *****");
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
    Console.WriteLine("Náhodná čísla:");
    for (int i = 0; i < n; i++)
    {
        // Horní mez metody Next se do výsledku nezahrnuje, proto hm + 1
        pole[i] = rnd.Next(dm, hm + 1);
        Console.Write($"{pole[i]}; ");
    }

    Console.WriteLine();

    // Hledání maxima a minima včetně pozice prvního výskytu
    // Pozice odpovídá indexu v poli, čísluje se tedy od 0
    int max = pole[0];
    int min = pole[0];
    int poziceMax = 0;
    int poziceMin = 0;

    for (int i = 1; i < n; i++)
    {
        // Ostré porovnání zajistí, že zůstane pozice prvního výskytu
        if (pole[i] > max)
        {
            max = pole[i];
            poziceMax = i;
        }

        if (pole[i] < min)
        {
            min = pole[i];
            poziceMin = i;
        }
    }

    // Počet a pozice všech maxim a minim
    int pocetMax = 0;
    int pocetMin = 0;
    string vsechnyPoziceMax = "";
    string vsechnyPoziceMin = "";

    for (int i = 0; i < n; i++)
    {
        if (pole[i] == max)
        {
            pocetMax++;
            vsechnyPoziceMax += $"{i}; ";
        }

        if (pole[i] == min)
        {
            pocetMin++;
            vsechnyPoziceMin += $"{i}; ";
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {poziceMax}");
    if (pocetMax > 1)
    {
        Console.WriteLine($"Počet maximálních hodnot: {pocetMax}");
        Console.WriteLine($"Pozice všech maxim: {vsechnyPoziceMax}");
    }

    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {poziceMin}");
    if (pocetMin > 1)
    {
        Console.WriteLine($"Počet minimálních hodnot: {pocetMin}");
        Console.WriteLine($"Pozice všech minim: {vsechnyPoziceMin}");
    }

    Console.WriteLine();

    // Přesýpací hodiny - výška i šířka odpovídá maximu
    if (max >= 3)
    {
        for (int radek = 0; radek < max; radek++)
        {
            // Počet hvězdiček v řádku
            int hvezdy;

            if (radek < (max + 1) / 2)
            {
                // Horní část - hvězdiček ubývá po dvou
                hvezdy = max - 2 * radek;
            }
            else
            {
                // Spodní část - zrcadlově k horní části
                hvezdy = max - 2 * (max - 1 - radek);
            }

            // Střídání barev řádků
            if (radek % 2 == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }

            // Odsazení, aby byl řádek vycentrovaný
            for (int i = 0; i < max - hvezdy; i++)
            {
                Console.Write(" ");
            }

            for (int i = 0; i < hvezdy; i++)
            {
                Console.Write("* ");
            }

            Console.WriteLine();
        }

        Console.ResetColor();
    }
    else
    {
        Console.WriteLine("Obrazec se vykresluje pouze pro maximum větší nebo rovno 3.");
    }

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
