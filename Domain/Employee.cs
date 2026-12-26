namespace WypozyczalniaSprzetu.Domain;

/// <summary>Pracownik uczelni.</summary>
public sealed class Employee : User
{
    public Employee(int id, string firstName, string lastName, string department)
        : base(id, firstName, lastName)
    {
        if (string.IsNullOrWhiteSpace(department))
            throw new ArgumentException("Nazwa wydziału nie może być pusta.", nameof(department));

        Department = department;
    }

    /// <summary>Wydział / jednostka organizacyjna.</summary>
    public string Department { get; }

    public override UserType Type => UserType.Employee;
}
