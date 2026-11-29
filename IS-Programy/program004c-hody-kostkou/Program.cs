string again = "a";

// Řídící cyklus programu
while(again.ToLower() == "a")
{
    // Vymazání konzole
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("*************************************************");
    Console.WriteLine("*********** Statistika hodů kostkou *************");
    Console.WriteLine("*************************************************");
    Console.WriteLine("**************** Jakub Konečný ******************");
    Console.WriteLine("*************************************************");
    Console.WriteLine();
    Console.WriteLine();

    // Načtení počtu hodů
    Console.Write("Zadejte počet hodů (celé kladné číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0) {
        Console.Write("Nezadali jste celé kladné číslo. Zadejte počet znovu: ");
    }

    // Deklarace pole a generátoru
    int[] hody = new int[n];
    Random rnd = new Random();

    // Naplnění pole hody kostkou (1 až 6)
    for (int i = 0; i < n; i++)
    {
        hody[i] = rnd.Next(1, 7);
    }

    // Četnost jednotlivých stěn - index 0 odpovídá číslu 1
    int[] cetnost = new int[6];
    foreach (int hod in hody)
    {
        cetnost[hod - 1]++;
    }

    Console.WriteLine();
    Console.WriteLine("=============================");
    for (int i = 0; i < cetnost.Length; i++)
    {
        double procenta = 100.0 * cetnost[i] / n;
        Console.WriteLine($"Číslo {i + 1}: {cetnost[i]}x ({procenta:F2} %)");
    }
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
