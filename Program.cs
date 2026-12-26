using System.Text;
using WypozyczalniaSprzetu.Ui;

// WypozyczalniaSprzetu — aplikacja konsolowa uczelnianej wypożyczalni sprzętu (ćwiczenie 2, APBD).
//
// Tryby uruchomienia:
//   dotnet run            -> automatyczny scenariusz demonstracyjny (bez wejścia użytkownika)
//   dotnet run -- --menu  -> interaktywne menu tekstowe
//   dotnet run -- --help  -> pomoc
//
// Program.cs celowo jest "chudy": tylko parsowanie argumentów i delegowanie
// do warstwy UI. Logika biznesowa jest w Services/, model w Domain/.

try
{
    Console.OutputEncoding = Encoding.UTF8;
}
catch (IOException)
{
    // Konsola nie pozwala zmienić kodowania — idziemy dalej z domyślnym.
}

if (args.Contains("--help") || args.Contains("-h"))
{
    Console.WriteLine("WypozyczalniaSprzetu — uczelniana wypożyczalnia sprzętu (APBD, cw. 2)");
    Console.WriteLine();
    Console.WriteLine("Tryby:");
    Console.WriteLine("  (bez argumentów)    automatyczny scenariusz demonstracyjny");
    Console.WriteLine("  --menu              interaktywne menu tekstowe");
    Console.WriteLine("  --help, -h          ta pomoc");
    return 0;
}

if (args.Contains("--menu"))
{
    InteractiveMenu.Run();
    return 0;
}

DemoScenario.Run();
return 0;
