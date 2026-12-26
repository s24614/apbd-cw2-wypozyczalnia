using System.Globalization;
using WypozyczalniaSprzetu.Domain;

namespace WypozyczalniaSprzetu.Ui;

/// <summary>
/// Pomocnicze metody wydruku do konsoli — wspólne dla scenariusza demo
/// i menu interaktywnego, żeby formatowanie nie było powielone.
/// </summary>
public static class ConsoleOutput
{
    private static readonly CultureInfo Pl = new("pl-PL");

    /// <summary>Formatuje kwotę po polsku (np. "30,00 zł").</summary>
    public static string Money(decimal value) => $"{value.ToString("0.00", Pl)} zł";

    /// <summary>Nagłówek kroku scenariusza / sekcji.</summary>
    public static void Step(string title)
    {
        Console.WriteLine();
        Console.WriteLine("=== " + title);
        Console.WriteLine(new string('=', title.Length + 4));
    }

    public static void Info(string message) => Console.WriteLine("  " + message);

    public static void Success(string message) => Console.WriteLine($"  [OK] {message}");

    public static void Blocked(string message) => Console.WriteLine($"  [BLOKOWANO] {message}");

    public static void PrintEquipment(Equipment e)
    {
        var status = e.Status switch
        {
            EquipmentStatus.Available => "dostępny",
            EquipmentStatus.InUse => "w użyciu",
            _ => $"niedostępny ({e.UnavailableReason})"
        };
        Console.WriteLine($"  - id {e.Id,2} | {e.Name,-18} | {e.ModelDescription,-42} | status: {status}");
    }

    public static void PrintUser(User u)
    {
        var extra = u switch
        {
            Student s => $"indeks: {s.IndexNumber}",
            Employee emp => $"wydział: {emp.Department}",
            _ => string.Empty
        };
        Console.WriteLine($"  - id {u.Id,2} | {u.FullName,-22} | typ: {u.Type,-8} | {extra}");
    }

    /// <param name="now">Czas odniesienia (zegar aplikacji) — dla wypożyczeń aktywnych decyduje o oznaczeniu "przeterminowane".</param>
    public static void PrintRental(Rental r, DateTime now)
    {
        string state;
        if (r.IsReturned)
        {
            state = r.WasReturnedOnTime()
                ? $"zwrot {r.ReturnedAt:yyyy-MM-dd HH:mm} (w terminie)"
                : $"zwrot {r.ReturnedAt:yyyy-MM-dd HH:mm} (PO TERMINIE)";
        }
        else
        {
            state = r.IsOverdue(now) ? "aktywne, przeterminowane" : "aktywne";
        }

        Console.WriteLine(
            $"  - wypoż. #{r.Id} | {r.Equipment.Name,-18} | {r.User.FullName,-22} | " +
            $"od {r.RentStart:yyyy-MM-dd HH:mm} na {r.DurationDays} dni | termin {r.DueDate:yyyy-MM-dd HH:mm} | " +
            $"{state} | kara: {Money(r.Penalty)}");
    }
}
