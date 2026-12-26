namespace WypozyczalniaSprzetu.Services;

/// <summary>
/// Źródło "obecnego" czasu dla logiki biznesowej.
/// Dzięki temu serwis wypożyczeń nie woła <c>DateTime.Now</c> bezpośrednio —
/// testy i scenariusz demonstracyjny mogą podstawić fałszywy zegar i
/// symulować upływ czasu (np. opóźniony zwrot).
/// </summary>
public interface IClock
{
    DateTime Now { get; }
}

/// <summary>Zegar systemowy (domyślny).</summary>
public sealed class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}

/// <summary>
/// Zegar sterowany ręcznie — służy w scenariuszu demonstracyjnym
/// do symulacji upływu czasu bez czekania.
/// </summary>
public sealed class FakeClock : IClock
{
    public FakeClock(DateTime? initial = null)
    {
        Now = initial ?? DateTime.Now.Date.AddHours(9);
    }

    public DateTime Now { get; private set; }

    /// <summary>Przesuwa zegar o podaną liczbę godzin.</summary>
    public void Advance(TimeSpan by) => Now = Now.Add(by);

    /// <summary>Ustawia zegar na podany moment.</summary>
    public void Set(DateTime value) => Now = value;
}
