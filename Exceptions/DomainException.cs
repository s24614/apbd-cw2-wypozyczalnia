namespace WypozyczalniaSprzetu.Exceptions;

/// <summary>
/// Podstawa dla wyjątków domenowych — sygnalizuje, że operacja została
/// zablokowana przez regułę biznesową (nie błąd programistyczny).
/// Warstwa UI łapie je jawnie i pokazuje czytelną wiadomość.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
