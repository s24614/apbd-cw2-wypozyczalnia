using WypozyczalniaSprzetu;
using System.Text.Json;
using WypozyczalniaSprzetu.BusinessRules;
using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Exceptions;
using WypozyczalniaSprzetu.Persistence;
using WypozyczalniaSprzetu.Services;

namespace WypozyczalniaSprzetu.Ui;

/// <summary>
/// Automatyczny scenariusz demonstracyjny (uruchamiany bez żadnego wejścia
/// użytkownika przez `dotnet run`). Pokazuje 7 wymaganych kroków plus
/// dodatkowe operacje (listy, filtry, zapis/odczyt JSON).
/// Do symulacji upływu czasu (zwrot w terminie / po terminie) używa
/// FakeClock zamiast czekania.
/// </summary>
public static class DemoScenario
{
    public static void Run()
    {
        // Zegar demonstracyjny: start o 9:00 "dzisiaj" — upływ czasu symulujemy
        // metodą Advance(), dzięki temu scenariusz działa zawsze i przewidywalnie.
        var clock = new FakeClock(DateTime.Today.AddHours(9));
        var app = WypozyczalniaApp.Create(clock);

        Console.WriteLine("WYPOŻYCZALNIA SPRZĘTU — scenariusz demonstracyjny");
        Console.WriteLine("Stan początkowy zegara: " + clock.Now + " (czas upływa sztucznie: FakeClock)");

        RunStep1_AddEquipment(app);
        RunStep2_AddUsers(app);
        RunStep3_ValidRentals(app);
        RunStep4_InvalidOperations(app);
        RunStep5_OnTimeReturn(app, clock);
        RunStep6_LateReturnWithPenalty(app, clock);
        RunStep7_FinalReport(app);
        RunStep8_JsonRoundTrip(app);

        Console.WriteLine();
        Console.WriteLine("Koniec scenariusza demonstracyjnego.");
    }

    // KROK 1: dodanie kilku egzemplarzy sprzętu różnych typów (+ operacje 3 i 4: listy).
    private static void RunStep1_AddEquipment(WypozyczalniaApp app)
    {
        ConsoleOutput.Step("KROK 1: Dodanie egzemplarzy sprzętu (różne typy)");

        var laptop1 = app.EquipmentFactory.CreateLaptop("Laptop Dell", 16, 8);
        var laptop2 = app.EquipmentFactory.CreateLaptop("Laptop Lenovo", 8, 4);
        var projector = app.EquipmentFactory.CreateProjector("Projektor Epson", 3500, "1920x1080");
        var camera = app.EquipmentFactory.CreateCamera("Aparat Canon", 24, supports4K: true);

        app.RentalService.AddEquipment(laptop1);
        app.RentalService.AddEquipment(laptop2);
        app.RentalService.AddEquipment(projector);
        app.RentalService.AddEquipment(camera);
        ConsoleOutput.Success("Dodano 4 egzemplarze sprzętu: 2 laptopy, 1 projektor, 1 aparat (id nadane przez system).");

        ConsoleOutput.Info("Lista całego sprzętu z aktualnym statusem (operacja 3):");
        foreach (var e in app.Reports.AllEquipment())
            ConsoleOutput.PrintEquipment(e);

        ConsoleOutput.Info("Tylko sprzęt dostępny do wypożyczenia (operacja 4):");
        foreach (var e in app.Reports.AvailableEquipment())
            ConsoleOutput.PrintEquipment(e);
    }

    // KROK 2: dodanie kilku użytkowników różnych typów.
    private static void RunStep2_AddUsers(WypozyczalniaApp app)
    {
        ConsoleOutput.Step("KROK 2: Dodanie użytkowników (różne typy)");

        var anna = app.UserFactory.CreateStudent("Anna", "Nowak", "12345");
        var bart = app.UserFactory.CreateStudent("Bartosz", "Kowalski", "12346");
        var maria = app.UserFactory.CreateEmployee("Maria", "Wisniewska", "Katedra Baz Danych");

        app.RentalService.AddUser(anna);
        app.RentalService.AddUser(bart);
        app.RentalService.AddUser(maria);
        ConsoleOutput.Success("Dodano 2 studentów i 1 pracownika.");

        foreach (var u in app.Users.All)
            ConsoleOutput.PrintUser(u);
    }

    // KROK 3: poprawne wypożyczenie sprzętu.
    private static void RunStep3_ValidRentals(WypozyczalniaApp app)
    {
        ConsoleOutput.Step("KROK 3: Poprawne wypożyczenie sprzętu");

        var anna = app.Users.All.First(u => u.FullName == "Anna Nowak");
        var laptop1 = app.Equipment.All.First(e => e.Name == "Laptop Dell");

        var rental = app.RentalService.Rent(anna, laptop1, durationDays: 3);
        ConsoleOutput.Success($"Anna Nowak wypożyczyła '{laptop1.Name}' na 3 dni.");
        ConsoleOutput.PrintRental(rental, app.Clock.Now);
    }

    // KROK 4: próby niepoprawnych operacji (niedostępny sprzęt + przekroczenie limitu).
    private static void RunStep4_InvalidOperations(WypozyczalniaApp app)
    {
        ConsoleOutput.Step("KROK 4: Próby niepoprawnych operacji");

        var anna = app.Users.All.First(u => u.FullName == "Anna Nowak");
        var camera = app.Equipment.All.First(e => e.Name == "Aparat Canon");
        var laptop2 = app.Equipment.All.First(e => e.Name == "Laptop Lenovo");
        var projector = app.Equipment.All.First(e => e.Name == "Projektor Epson");

        // 4a. Aparat trafia na serwis, potem ktoś próbuje go wypożyczyć.
        app.RentalService.MarkEquipmentUnavailable(camera.Id, "uszkodzenie — serwis");
        ConsoleOutput.Info($"Aparat oznaczono jako niedostępny (powód: uszkodzenie). Próbujemy go wypożyczyć:");
        try
        {
            app.RentalService.Rent(anna, camera, durationDays: 1);
        }
        catch (EquipmentNotAvailableException ex)
        {
            ConsoleOutput.Blocked(ex.Message);
        }

        // 4b. Student bierze drugi sprzęt (limit studenta = 2) ...
        var secondRental = app.RentalService.Rent(anna, projector, durationDays: 2);
        ConsoleOutput.Success($"Anna wypożyczyła dodatkowo '{projector.Name}' (drugie aktywne wypożyczenie).");

        // 4c. ... i trzeci już nie może, bo przekroczyłaby limit.
        ConsoleOutput.Info("Anna próbuje wypożyczyć jeszcze 'Laptop Lenovo' (trzecie wypożyczenie):");
        try
        {
            app.RentalService.Rent(anna, laptop2, durationDays: 1);
        }
        catch (RentalLimitExceededException ex)
        {
            ConsoleOutput.Blocked(ex.Message);
        }

        ConsoleOutput.Info("Aktywne wypożyczenia Anny Nowak (operacja 8):");
        foreach (var r in app.Reports.ActiveRentalsOf(anna))
            ConsoleOutput.PrintRental(r, app.Clock.Now);

        ConsoleOutput.Info("Lista przeterminowanych wypożyczeń (operacja 9) — jeszcze nie ma:");
        var overdue = app.Reports.OverdueRentals();
        ConsoleOutput.Info(overdue.Count == 0 ? "(brak)" : string.Empty);
        foreach (var r in overdue)
            ConsoleOutput.PrintRental(r, app.Clock.Now);
    }

    // KROK 5: zwrot sprzętu w terminie.
    private static void RunStep5_OnTimeReturn(WypozyczalniaApp app, FakeClock clock)
    {
        ConsoleOutput.Step("KROK 5: Zwrot sprzętu w terminie");

        clock.Advance(TimeSpan.FromDays(1));
        ConsoleOutput.Info($"Upłynął 1 dzień (zegar: {clock.Now}). Anna zwraca projektor (termin: 2 dni).");

        var projectorRental = app.Rentals.All.First(r => !r.IsReturned && r.Equipment.Name == "Projektor Epson");
        var returned = app.RentalService.ReturnRental(projectorRental.Id);
        ConsoleOutput.Success($"Zwrot w terminie — kara: {ConsoleOutput.Money(returned.Penalty)}.");
        ConsoleOutput.PrintRental(returned, app.Clock.Now);
    }

    // KROK 6: zwrot opóźniony skutkujący naliczeniem kary.
    private static void RunStep6_LateReturnWithPenalty(WypozyczalniaApp app, FakeClock clock)
    {
        ConsoleOutput.Step("KROK 6: Zwrot opóźniony — naliczenie kary");

        var maria = app.Users.All.First(u => u.FullName == "Maria Wisniewska");
        var laptop2 = app.Equipment.All.First(e => e.Name == "Laptop Lenovo");

        var rental = app.RentalService.Rent(maria, laptop2, durationDays: 2);
        ConsoleOutput.Success($"Pracownik Maria Wisniewska wypożyczyła '{laptop2.Name}' na 2 dni.");

        // Upływ czasu: 4 dni od wypożyczenia -> 2 dni po terminie.
        clock.Advance(TimeSpan.FromDays(4));
        ConsoleOutput.Info($"Upłynęły kolejne 4 dni (zegar: {clock.Now}) — termin zwrotu minął.");

        ConsoleOutput.Info("Lista przeterminowanych wypożyczeń (operacja 9):");
        foreach (var r in app.Reports.OverdueRentals())
            ConsoleOutput.PrintRental(r, app.Clock.Now);

        var returned = app.RentalService.ReturnRental(rental.Id);
        ConsoleOutput.Success($"Zwrot opóźniony o 2 dni — naliczona kara: {ConsoleOutput.Money(returned.Penalty)}.");
        ConsoleOutput.PrintRental(returned, app.Clock.Now);

        ConsoleOutput.Info("Przypomnienie reguły kary (BusinessRules.LateFeePolicy):");
        var policy = LateFeePolicyInfo();
        ConsoleOutput.Info(policy);
    }

    private static string LateFeePolicyInfo()
    {
        var p = LateFeePolicy.Default;
        return $"kara {ConsoleOutput.Money(p.PenaltyPerDay)} za każdy rozpoczęty dzień opóźnienia " +
               $"po {p.GracePeriodHours} h okresie łaski, sufit {p.MaxDaysBilled} dni";
    }

    // KROK 7: raport końcowy o stanie systemu.
    private static void RunStep7_FinalReport(WypozyczalniaApp app)
    {
        ConsoleOutput.Step("KROK 7: Raport końcowy o stanie wypożyczalni");

        Console.WriteLine();
        Console.WriteLine(app.Reports.BuildSummaryReport());
        Console.WriteLine();

        ConsoleOutput.Info("Ostateczna lista całego sprzętu (operacja 3):");
        foreach (var e in app.Reports.AllEquipment())
            ConsoleOutput.PrintEquipment(e);

        ConsoleOutput.Info("Sprzęt dostępny (operacja 4):");
        foreach (var e in app.Reports.AvailableEquipment())
            ConsoleOutput.PrintEquipment(e);
    }

    // KROK 8 (dla chętnych): zapis stanu do JSON i odczyt do nowego instancji.
    private static void RunStep8_JsonRoundTrip(WypozyczalniaApp app)
    {
        ConsoleOutput.Step("KROK 8 (opcja): Zapis i odczyt stanu do/pliku JSON");

        var path = "stan_wypozyczalni.json";
        try
        {
            JsonStateStore.Save(app.Equipment, app.Users, app.Rentals, path);
            ConsoleOutput.Success($"Stan zapisany do pliku: {path}");

            var reloaded = WypozyczalniaApp.Create();
            JsonStateStore.Load(reloaded.Equipment, reloaded.Users, reloaded.Rentals, path);
            ConsoleOutput.Success(
                $"Stan odczytany do nowej instancji: {reloaded.Equipment.All.Count} sprzętów, " +
                $"{reloaded.Users.All.Count} użytkowników, {reloaded.Rentals.All.Count} wypożyczeń.");

            var sample = reloaded.Rentals.All.First(r => r.Penalty > 0);
            ConsoleOutput.Info($"Sprawdzenie referencji po odczycie: wypoż. #{sample.Id} -> " +
                               $"'{sample.Equipment.Name}' (id {sample.Equipment.Id}) wypożyczył(a) {sample.User.FullName}; kara: {ConsoleOutput.Money(sample.Penalty)}.");
        }
        catch (Exception ex) when (ex is FileNotFoundException or JsonException or IOException)
        {
            ConsoleOutput.Blocked($"Błąd zapisu/odczytu JSON: {ex.Message}");
        }
    }
}
