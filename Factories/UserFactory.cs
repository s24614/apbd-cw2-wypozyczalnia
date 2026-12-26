using WypozyczalniaSprzetu.Domain;

namespace WypozyczalniaSprzetu.Factories;

/// <summary>
/// Miejsce powstawania użytkowników (nadawanie id generowanego przez system).
/// </summary>
public sealed class UserFactory
{
    private readonly IdGenerator _idGenerator;

    public UserFactory(IdGenerator? idGenerator = null)
    {
        _idGenerator = idGenerator ?? new IdGenerator();
    }

    public Student CreateStudent(string firstName, string lastName, string indexNumber)
        => new(_idGenerator.Next(), firstName, lastName, indexNumber);

    public Employee CreateEmployee(string firstName, string lastName, string department)
        => new(_idGenerator.Next(), firstName, lastName, department);
}
