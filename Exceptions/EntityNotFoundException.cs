namespace WypozyczalniaSprzetu.Exceptions;

/// <summary>Podmiot (sprzęt, użytkownik, wypożyczenie) o podanym id nie istnieje.</summary>
public sealed class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityType, int id)
        : base($"Nie znaleziono {entityType} o id = {id}.")
    {
    }
}
