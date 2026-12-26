using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Exceptions;

namespace WypozyczalniaSprzetu.Stores;

/// <summary>In-memory implementacja <see cref="IEquipmentStore"/>.</summary>
public sealed class EquipmentStore : IEquipmentStore
{
    private readonly List<Equipment> _items = new();

    public IReadOnlyList<Equipment> All => _items;

    public void Add(Equipment equipment) => _items.Add(equipment);

    public Equipment GetById(int id)
        => _items.FirstOrDefault(e => e.Id == id)
           ?? throw new EntityNotFoundException("sprzęt", id);

    public IEnumerable<Equipment> Available()
        => _items.Where(e => e.IsAvailable);
}
