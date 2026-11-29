string again = "a";

// Řídící cyklus programu
while(again.ToLower() == "a")
{
    // Vymazání konzole
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("*************************************************");
    Console.WriteLine("***************** Hádání čísla ******************");
    Console.WriteLine("*************************************************");
    Console.WriteLine("**************** Jakub Konečný ******************");
    Console.WriteLine("*************************************************");
    Console.WriteLine();
    Console.WriteLine();

    // Meze, ve kterých se hádá
    int dm = 1;
    int hm = 100;

    // Generátor pseudonáhodných čísel - horní mez se nezahrnuje, proto hm + 1
    Random rnd = new Random();
    int tajne = rnd.Next(dm, hm + 1);

    Console.WriteLine($"Myslím si celé číslo od {dm} do {hm}. Uhodnete ho?");
    Console.WriteLine();

    int pokusy = 0;
    int tip;

    do
    {
        Console.Write("Váš tip: ");
        while(!int.TryParse(Console.ReadLine(), out tip) || tip < dm || tip > hm) {
            Console.Write($"Zadejte celé číslo od {dm} do {hm}: ");
        }
        pokusy++;

        if (tip < tajne)
        {
            Console.WriteLine("Hledané číslo je větší.");
        }
        else if (tip > tajne)
        {
            Console.WriteLine("Hledané číslo je menší.");
        }
    } while (tip != tajne);

    Console.WriteLine();
    Console.WriteLine($"Správně! Počet pokusů: {pokusy}");

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
