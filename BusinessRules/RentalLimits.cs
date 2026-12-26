using WypozyczalniaSprzetu.Domain;

namespace WypozyczalniaSprzetu.BusinessRules;

/// <summary>
/// JEDYNE miejsce w projekcie, gdzie zdefiniowane są limity liczby
/// aktywnych wypożyczeń per typ użytkownika. Zmiana limitu = zmiana
/// jednej stałej tutaj, bez dotykania serwisu wypożyczeń ani UI.
/// </summary>
public static class RentalLimits
{
    /// <summary>Maksymalna liczba jednocześnie aktywnych wypożyczeń studenta.</summary>
    public const int StudentMax = 2;

    /// <summary>Maksymalna liczba jednocześnie aktywnych wypożyczeń pracownika.</summary>
    public const int EmployeeMax = 5;

    /// <summary>Zwraca limit dla podanego typu użytkownika.</summary>
    public static int GetLimit(UserType type) => type switch
    {
        UserType.Student => StudentMax,
        UserType.Employee => EmployeeMax,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Nieznany typ użytkownika.")
    };
}
