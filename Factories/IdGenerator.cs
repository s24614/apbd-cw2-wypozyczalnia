namespace WypozyczalniaSprzetu.Factories;

/// <summary>
/// Prosty generator unikalnych identyfikatorów liczbowych.
/// Jeden generator = jeden obszar id (sprzęt, użytkownicy, wypożyczenia
/// mają osobne liczniki, więc id są unikalne w obrębie typu).
/// </summary>
public sealed class IdGenerator
{
    private int _next;

    /// <summary>Następny identyfikator (1, 2, 3, ...).</summary>
    public int Next() => ++_next;
}
