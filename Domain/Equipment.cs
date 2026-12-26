using WypozyczalniaSprzetu.Exceptions;

namespace WypozyczalniaSprzetu.Domain;

/// <summary>
/// Wspólna część wszystkich typów sprzętu wypożyczalni.
/// Trzyma dane wspólne (id nadawany przez system, nazwa, status) oraz
/// metody zarządzania statusem — zmiana statusu może naruszać reguły
/// domenowe, więc jest tu walidowana, a nie w UI.
/// </summary>
public abstract class Equipment
{
    protected Equipment(int id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nazwa sprzętu nie może być pusta.", nameof(name));

        Id = id;
        Name = name;
        Status = EquipmentStatus.Available;
    }

    /// <summary>Unikalny identyfikator generowany przez system (fabryka).</summary>
    public int Id { get; }

    public string Name { get; }

    public EquipmentStatus Status { get; private set; }

    /// <summary>Powód niedostępności (np. "uszkodzenie"), gdy status to <see cref="EquipmentStatus.Unavailable"/>.</summary>
    public string? UnavailableReason { get; private set; }

    /// <summary>Czy sprzęt może być wypożyczony.</summary>
    public bool IsAvailable => Status == EquipmentStatus.Available;

    /// <summary>Opis cech specyficznych typu (do wyświetlania).</summary>
    public abstract string ModelDescription { get; }

    public override string ToString() => $"{Name} [id: {Id}, {ModelDescription}, status: {Status}]";

    /// <summary>Przejście w stan "w użyciu" (po wypożyczeniu).</summary>
    public void MarkInUse()
    {
        if (Status != EquipmentStatus.Available)
            throw new DomainException($"Nie można zarejestrować wypożyczenia sprzętu '{Name}' — status: {Status}.");

        Status = EquipmentStatus.InUse;
    }

    /// <summary>Oznaczenie sprzętu jako niedostępnego (np. uszkodzenie, serwis).</summary>
    public void MarkUnavailable(string reason)
    {
        if (Status != EquipmentStatus.Available)
            throw new DomainException($"Nie można oznaczyć sprzętu '{Name}' jako niedostępnego — status: {Status}.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Powód niedostępności nie może być pusty.", nameof(reason));

        Status = EquipmentStatus.Unavailable;
        UnavailableReason = reason;
    }

    /// <summary>Przywrócenie dostępności (po zwrocie lub usunięciu usterki).</summary>
    public void MarkAvailable()
    {
        Status = EquipmentStatus.Available;
        UnavailableReason = null;
    }
}
