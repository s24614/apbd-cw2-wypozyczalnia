namespace WypozyczalniaSprzetu.Domain;

/// <summary>
/// Status dostępności egzemplarza sprzętu.
/// </summary>
public enum EquipmentStatus
{
    /// <summary>Sprzęt może być wypożyczony.</summary>
    Available,

    /// <summary>Sprzęt jest aktualnie wypożyczony.</summary>
    InUse,

    /// <summary>Sprzęt jest niedostępny (np. uszkodzony, w serwisie) — nie można go wypożyczyć.</summary>
    Unavailable
}
