namespace WypozyczalniaSprzetu.Exceptions;

/// <summary>Sprzęt jest niedostępny (uszkodzony, w serwisie lub już wypożyczony).</summary>
public sealed class EquipmentNotAvailableException : DomainException
{
    public EquipmentNotAvailableException(string equipmentName, string reason)
        : base($"Sprzęt '{equipmentName}' jest niedostępny ({reason}) — wypożyczenie zablokowane.")
    {
    }
}
