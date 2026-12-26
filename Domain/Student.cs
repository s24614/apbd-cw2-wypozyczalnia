namespace WypozyczalniaSprzetu.Domain;

/// <summary>Student uczelni.</summary>
public sealed class Student : User
{
    public Student(int id, string firstName, string lastName, string indexNumber)
        : base(id, firstName, lastName)
    {
        if (string.IsNullOrWhiteSpace(indexNumber))
            throw new ArgumentException("Numer indeksu nie może być pusty.", nameof(indexNumber));

        IndexNumber = indexNumber;
    }

    /// <summary>Numer indeksu.</summary>
    public string IndexNumber { get; }

    public override UserType Type => UserType.Student;
}
