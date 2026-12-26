namespace WypozyczalniaSprzetu.Domain;

/// <summary>
/// Wspólna część wszystkich typów użytkowników.
/// Sam limit aktywnych wypożyczeń NIE siedzi w podklasach — znajduje się
/// w centralnej klasie <c>BusinessRules.RentalLimits</c>, żeby regułę dało się
/// zmienić w jednym miejscu.
/// </summary>
public abstract class User
{
    protected User(int id, string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Imię nie może być puste.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Nazwisko nie może być puste.", nameof(lastName));

        Id = id;
        FirstName = firstName;
        LastName = lastName;
    }

    /// <summary>Unikalny identyfikator generowany przez system (fabryka).</summary>
    public int Id { get; }

    public string FirstName { get; }

    public string LastName { get; }

    /// <summary>Typ użytkownika — determinuje np. limit aktywnych wypożyczeń.</summary>
    public abstract UserType Type { get; }

    public string FullName => $"{FirstName} {LastName}";

    public override string ToString() => $"{FullName} [id: {Id}, typ: {Type}]";
}
