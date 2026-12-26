namespace WypozyczalniaSprzetu.BusinessRules;

/// <summary>
/// JEDYNE miejsce w projekcie, gdzie zdefiniowana jest reguła naliczania
/// kary za opóźniony zwrot.
///
/// Reguła (czytelna i łatwa do zmiany):
///   1. Zwrot do <see cref="GracePeriodHours"/> godzin po terminie jest bezpłatny.
///   2. Każdy rozpoczęty dzień opóźnienia powyżej okresu łaski kosztuje
///      <see cref="PenaltyPerDay"/> zł.
///   3. Kara jest liczona maksymalnie do <see cref="MaxDaysBilled"/> dni opóźnienia.
///
/// Zmiana reguły = zmiana wartości w konstruktorze <see cref="LateFeePolicy.Default"/>
/// lub podmiana innej instancji w serwisie — bez dotykania logiki wypożyczeń.
/// </summary>
public sealed class LateFeePolicy
{
    /// <summary>Reguła domyślna wypożyczalni: 15 zł za dzień opóźnienia, 12 h okresu łaski, sufit 30 dni.</summary>
    public static readonly LateFeePolicy Default = new(penaltyPerDay: 15.00m, gracePeriodHours: 12, maxDaysBilled: 30);

    /// <summary>Kwota kary za jeden rozpoczęty dzień opóźnienia (po okresie łaski).</summary>
    public decimal PenaltyPerDay { get; }

    /// <summary>Bezpłatny okres po terminie zwrotu, w godzinach.</summary>
    public int GracePeriodHours { get; }

    /// <summary>Maksymalna liczba dni opóźnienia, za jakie naliczana jest kara.</summary>
    public int MaxDaysBilled { get; }

    public LateFeePolicy(decimal penaltyPerDay, int gracePeriodHours, int maxDaysBilled)
    {
        if (penaltyPerDay < 0)
            throw new ArgumentException("Stawka kary za dzień nie może być ujemna.", nameof(penaltyPerDay));
        if (gracePeriodHours < 0)
            throw new ArgumentException("Okres łaski nie może być ujemny.", nameof(gracePeriodHours));
        if (maxDaysBilled <= 0)
            throw new ArgumentException("Sufit dni karnych musi być większy od zera.", nameof(maxDaysBilled));

        PenaltyPerDay = penaltyPerDay;
        GracePeriodHours = gracePeriodHours;
        MaxDaysBilled = maxDaysBilled;
    }

    /// <summary>
    /// Nalicza karę za zwrot po terminie. Zwraca 0, gdy zwrot jest w terminie
    /// (lub mieści się w okresie łaski).
    /// </summary>
    public decimal ComputePenalty(DateTime dueDate, DateTime returnDate)
    {
        var delay = returnDate - dueDate;
        if (delay <= TimeSpan.Zero)
            return 0m;

        var billableDelay = delay - TimeSpan.FromHours(GracePeriodHours);
        if (billableDelay <= TimeSpan.Zero)
            return 0m;

        // Każdy rozpoczęty dzień opóźnienia jest doliczany, z sufitem.
        var days = (int)Math.Ceiling(billableDelay.TotalDays);
        days = Math.Min(days, MaxDaysBilled);

        return days * PenaltyPerDay;
    }
}
