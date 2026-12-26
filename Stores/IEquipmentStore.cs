using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Exceptions;

namespace WypozyczalniaSprzetu.Stores;

/// <summary>
/// Warstwa przechowywania sprzętu (w pamięci). Tylko przechowywanie i
/// wyszukiwanie — żadnych reguł biznesowych.
/// </summary>
public interface IEquipmentStore
{
    IReadOnlyList<Equipment> All { get; }

    void Add(Equipment equipment);

    /// <summary>Zwraca sprzęt o podanym id albo rzuca <see cref="EntityNotFoundException"/>.</summary>
    Equipment GetById(int id);

    /// <summary>Wszystkie egzemplarze, które można wypożyczyć.</summary>
    IEnumerable<Equipment> Available();
}
