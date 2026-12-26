namespace WypozyczalniaSprzetu.Exceptions;

/// <summary>Użytkownik przekroczył dozwoloną liczbę aktywnych wypożyczeń.</summary>
public sealed class RentalLimitExceededException : DomainException
{
    public string UserName { get; }
    public int Limit { get; }
    public int ActiveCount { get; }

    public RentalLimitExceededException(string userName, int limit, int activeCount)
        : base($"Użytkownik '{userName}' ma już {activeCount} aktywne wypożyczenia, a dozwolony limit to {limit} — wypożyczenie zablokowane.")
    {
        UserName = userName;
        Limit = limit;
        ActiveCount = activeCount;
    }
}
