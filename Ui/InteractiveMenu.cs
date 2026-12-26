using System.Text;
using System.Text.Json;
using WypozyczalniaSprzetu;
using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Exceptions;
using WypozyczalniaSprzetu.Persistence;

namespace WypozyczalniaSprzetu.Ui;

/// <summary>
/// Pełne interaktywne menu tekstowe (opcja "dla chętnych").
/// Uruchamiane flagą `--menu`. Menu nie zna reguł biznesowych —
/// tylko zbiera dane od użytkownika, wywołuje serwis i pokazuje wynik
/// (w tym jawne komunikaty o zablokowanych operacjach).
/// </summary>
public static class InteractiveMenu
{
    private const string DefaultDataFile = "stan_wypozyczalni.json";

    public static void Run()
    {
        var app = WypozyczalniaApp.Create();

        Console.WriteLine("WYPOŻYCZALNIA SPRZĘTU — menu interaktywne");
        Console.WriteLine("Podpowiedź: dodaj najpierw sprzęt (poz. 2) i użytkowników (poz. 1), potem wypożyczaj (poz. 5).");

        while (true)
        {
            PrintMenu();
            var choice = ReadLine("Wybór: ");
            if (choice == null)
            {
                // Koniec strumienia wejścia (EOF) — wychodzimy zamiast zapętlania się.
                Console.WriteLine("Koniec wejścia — wychodzę.");
                return;
            }

            try
            {
                switch (choice.Trim())
                {
                    case "1": AddUser(app); break;
                    case "2": AddEquipment(app); break;
                    case "3": ListAllEquipment(app); break;
                    case "4": ListAvailableEquipment(app); break;
                    case "5": RentEquipment(app); break;
                    case "6": ReturnEquipment(app); break;
                    case "7": MarkUnavailable(app); break;
                    case "8": ShowActiveRentals(app); break;
                    case "9": ShowOverdue(app); break;
                    case "10": ShowReport(app); break;
                    case "11": SaveState(app); break;
                    case "12": LoadState(app); break;
                    case "0":
                        Console.WriteLine("Do widzenia!");
                        return;
                    default:
                        Console.WriteLine("  Nieznany wybór.");
                        break;
                }
            }
            catch (DomainException ex)
            {
                ConsoleOutput.Blocked(ex.Message);
            }
            catch (Exception ex) when (ex is ArgumentException or FileNotFoundException or JsonException or IOException)
            {
                ConsoleOutput.Blocked("Błąd operacji: " + ex.Message);
            }

            Console.WriteLine();
            Console.Write("Naciśnij Enter, aby kontynuować...");
            if (Console.ReadLine() == null)
                return; // EOF — kończymy menu

            // Czyścimy ekran tylko na prawdziwej konsoli — przy przekierowanym
            // wyjściu Console.Clear() rzuca IOException.
            try
            {
                Console.Clear();
            }
            catch (Exception)
            {
                // brak bufora konsoli — pomijamy czyszczenie
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("=== MENU ===");
        Console.WriteLine(" 1. Dodaj użytkownika");
        Console.WriteLine(" 2. Dodaj sprzęt");
        Console.WriteLine(" 3. Lista całego sprzętu (ze statusem)");
        Console.WriteLine(" 4. Lista sprzętu dostępnego");
        Console.WriteLine(" 5. Wypożycz sprzęt");
        Console.WriteLine(" 6. Zwróć sprzęt (kara za opóźnienie jest naliczana automatycznie)");
        Console.WriteLine(" 7. Oznacz sprzęt jako niedostępny");
        Console.WriteLine(" 8. Aktywne wypożyczenia użytkownika");
        Console.WriteLine(" 9. Lista przeterminowanych wypożyczeń");
        Console.WriteLine("10. Raport podsumowujący (z filtrami)");
        Console.WriteLine("11. Zapisz stan do pliku JSON");
        Console.WriteLine("12. Wczytaj stan z pliku JSON");
        Console.WriteLine(" 0. Wyjdź");
    }

    // ---- pomocnicze odczyty z konsoli ----

    private static string? ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            var text = ReadLine(prompt);
            if (int.TryParse(text, out var value))
                return value;
            Console.WriteLine("  Podaj poprawną liczbę całkowitą.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            var text = ReadLine(prompt);
            if (int.TryParse(text, out var value) && value > 0)
                return value;
            Console.WriteLine("  Podaj liczbę całkowitą większą od zera.");
        }
    }

    // ---- operacje ----

    private static void AddUser(WypozyczalniaApp app)
    {
        Console.WriteLine("--- Dodaj użytkownika");
        Console.WriteLine("Typ: 1 = Student, 2 = Pracownik");
        var type = ReadLine("Wybierz typ: ");

        User user;
        if (type == "1")
        {
            user = app.UserFactory.CreateStudent(
                AskName("Imię"), AskName("Nazwisko"),
                AskName("Numer indeksu"));
        }
        else
        {
            user = app.UserFactory.CreateEmployee(
                AskName("Imię"), AskName("Nazwisko"),
                AskName("Wydział / jednostka"));
        }

        app.RentalService.AddUser(user);
        ConsoleOutput.Success($"Dodano użytkownika: {user}");
    }

    private static string AskName(string prompt)
    {
        while (true)
        {
            var text = ReadLine(prompt + ": ");
            if (!string.IsNullOrWhiteSpace(text))
                return text!;
            Console.WriteLine("  Wartość nie może być pusta.");
        }
    }

    private static void AddEquipment(WypozyczalniaApp app)
    {
        Console.WriteLine("--- Dodaj sprzęt");
        Console.WriteLine("Typ: 1 = Laptop, 2 = Projektor, 3 = Aparat");
        var type = ReadLine("Wybierz typ: ");
        var name = AskName("Nazwa sprzętu");

        Equipment equipment = type switch
        {
            "1" => app.EquipmentFactory.CreateLaptop(name, ReadPositiveInt("RAM (GB)"), ReadPositiveInt("Liczba rdzeni CPU")),
            "2" => app.EquipmentFactory.CreateProjector(name, ReadPositiveInt("Jasność (lumeny)"), AskName("Rozdzielczość (np. 1920x1080)")),
            "3" => app.EquipmentFactory.CreateCamera(name, ReadPositiveInt("Megapiksele"), ReadYesNo("Nagrywanie 4K?")),
            _ => throw new ArgumentException("Nieznany typ sprzętu (1, 2 lub 3).")
        };

        app.RentalService.AddEquipment(equipment);
        ConsoleOutput.Success($"Dodano sprzęt: {equipment}");
    }

    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            var text = (ReadLine(prompt + " (t/n)") ?? string.Empty).ToLowerInvariant();
            if (text is "t" or "tak" or "y")
                return true;
            if (text is "n" or "nie" or "no")
                return false;
        }
    }

    private static void ListAllEquipment(WypozyczalniaApp app)
    {
        ConsoleOutput.Step("Lista całego sprzętu");
        foreach (var e in app.Reports.AllEquipment())
            ConsoleOutput.PrintEquipment(e);
    }

    private static void ListAvailableEquipment(WypozyczalniaApp app)
    {
        ConsoleOutput.Step("Sprzęt dostępny do wypożyczenia");
        var available = app.Reports.AvailableEquipment();
        if (available.Count == 0)
        {
            ConsoleOutput.Info("(brak dostępnego sprzętu)");
            return;
        }
        foreach (var e in available)
            ConsoleOutput.PrintEquipment(e);
    }

    private static void RentEquipment(WypozyczalniaApp app)
    {
        Console.WriteLine("--- Wypożycz sprzęt");
        var userId = ReadInt("Id użytkownika");
        var equipmentId = ReadInt("Id sprzętu");
        var days = ReadPositiveInt("Na ile dni?");

        var user = app.Users.GetById(userId);
        var equipment = app.Equipment.GetById(equipmentId);
        var rental = app.RentalService.Rent(user, equipment, days);

        ConsoleOutput.Success($"Wypożyczenie #{rental.Id} zarejestrowane. Termin zwrotu: {rental.DueDate:yyyy-MM-dd HH:mm}");
    }

    private static void ReturnEquipment(WypozyczalniaApp app)
    {
        Console.WriteLine("--- Zwrot sprzętu");
        var rentalId = ReadInt("Id wypożyczenia");
        var rental = app.RentalService.ReturnRental(rentalId);

        ConsoleOutput.Success($"Zwrot zarejestrowany. Kara: {ConsoleOutput.Money(rental.Penalty)}.");
        ConsoleOutput.PrintRental(rental, app.Clock.Now);
    }

    private static void MarkUnavailable(WypozyczalniaApp app)
    {
        Console.WriteLine("--- Oznacz sprzęt jako niedostępny");
        var equipmentId = ReadInt("Id sprzętu");
        var reason = AskName("Powód (np. uszkodzenie, serwis)");

        app.RentalService.MarkEquipmentUnavailable(equipmentId, reason);
        ConsoleOutput.Success($"Sprzęt o id {equipmentId} oznaczony jako niedostępny ({reason}).");
    }

    private static void ShowActiveRentals(WypozyczalniaApp app)
    {
        Console.WriteLine("--- Aktywne wypożyczenia użytkownika");
        var userId = ReadInt("Id użytkownika");
        var user = app.Users.GetById(userId);

        ConsoleOutput.Step($"Aktywne wypożyczenia: {user.FullName}");
        var rentals = app.Reports.ActiveRentalsOf(user);
        if (rentals.Count == 0)
        {
            ConsoleOutput.Info("(brak aktywnych wypożyczeń)");
            return;
        }
        foreach (var r in rentals)
            ConsoleOutput.PrintRental(r, app.Clock.Now);
    }

    private static void ShowOverdue(WypozyczalniaApp app)
    {
        ConsoleOutput.Step("Przeterminowane wypożyczenia");
        var rentals = app.Reports.OverdueRentals();
        if (rentals.Count == 0)
        {
            ConsoleOutput.Info("(brak przeterminowanych wypożyczeń)");
            return;
        }
        foreach (var r in rentals)
            ConsoleOutput.PrintRental(r, app.Clock.Now);
    }

    private static void ShowReport(WypozyczalniaApp app)
    {
        Console.WriteLine("--- Raport");
        Console.WriteLine("Filtr: 1 = pełny raport, 2 = tylko sprzęt dostępny, 3 = tylko przeterminowane wypożyczenia");
        var filter = ReadLine("Wybierz filtr: ");

        switch (filter)
        {
            case "2":
                ListAvailableEquipment(app);
                return;
            case "3":
                ShowOverdue(app);
                return;
            default:
                Console.WriteLine();
                Console.WriteLine(app.Reports.BuildSummaryReport());
                return;
        }
    }

    private static void SaveState(WypozyczalniaApp app)
    {
        var path = ReadLine($"Nazwa pliku (domyślnie: {DefaultDataFile})");
        if (string.IsNullOrWhiteSpace(path))
            path = DefaultDataFile;

        JsonStateStore.Save(app.Equipment, app.Users, app.Rentals, path!);
        ConsoleOutput.Success($"Stan zapisany do: {path}");
    }

    private static void LoadState(WypozyczalniaApp app)
    {
        var path = ReadLine($"Nazwa pliku (domyślnie: {DefaultDataFile})");
        if (string.IsNullOrWhiteSpace(path))
            path = DefaultDataFile;

        // Wczytanie dokłada dane do bieżącego stanu (w praktyce najpierw by wyjść z danych
        // albo uruchomić aplikację od nowa).
        JsonStateStore.Load(app.Equipment, app.Users, app.Rentals, path!);
        ConsoleOutput.Success($"Stan wczytany z: {path}");
    }
}
