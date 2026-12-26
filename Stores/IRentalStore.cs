using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Exceptions;

namespace WypozyczalniaSprzetu.Stores;

/// <summary>
/// Warstwa przechowywania wypożyczeń (w pamięci) z prostymi zapytaniami.
/// Serwisy czytają stąd aktywna/przeterminowane wypożyczenia, dzięki czemu
/// raporty nie zależą od samej logiki wypożyczeń.
/// </summary>
public interface IRentalStore
{
    IReadOnlyList<Rental> All { get; }

    void Add(Rental rental);

    /// <summary>Zwraca wypożyczenie o podanym id albo rzuca <see cref="EntityNotFoundException"/>.</summary>
    Rental GetById(int id);

    /// <summary>Aktywne (niezwrócone) wypożyczenia danego użytkownika.</summary>
    IEnumerable<Rental> ActiveFor(User user);

    /// <summary>Aktywne wypożyczenia, których termin minął (stan na moment <paramref name="now"/>).</summary>
    IEnumerable<Rental> Overdue(DateTime now);

    /// <summary>Pozostała (niezwrócona) część wypożyczeń.</summary>
    IEnumerable<Rental> Active();
}
