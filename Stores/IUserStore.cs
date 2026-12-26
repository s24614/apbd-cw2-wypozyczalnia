using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Exceptions;

namespace WypozyczalniaSprzetu.Stores;

/// <summary>
/// Warstwa przechowywania użytkowników (w pamięci). Tylko przechowywanie
/// i wyszukiwanie — żadnych reguł biznesowych.
/// </summary>
public interface IUserStore
{
    IReadOnlyList<User> All { get; }

    void Add(User user);

    /// <summary>Zwraca użytkownika o podanym id albo rzuca <see cref="EntityNotFoundException"/>.</summary>
    User GetById(int id);
}
