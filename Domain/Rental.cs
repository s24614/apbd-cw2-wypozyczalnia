namespace WypozyczalniaSprzetu.Domain;

/// <summary>
/// Wypożyczenie: kto, co, kiedy wypożyczył, na jak długo,
/// czy zwrot nastąpił (i czy był terminowy) oraz naliczona kara.
/// Obiekt jest po utworzeniu niezmienialny z wyjątkiem faktu zwrotu —
/// zwrotu dokonuje metoda <see cref="CompleteReturn"/> i tylko ona.
/// </summary>
public sealed class Rental
{
    public Rental(int id, User user, Equipment equipment, DateTime rentStart, int durationDays)
    {
        if (durationDays <= 0)
            throw new ArgumentException("Okres wypożyczenia musi być większy od zera.", nameof(durationDays));

        Id = id;
        User = user;
        Equipment = equipment;
        RentStart = rentStart;
        DurationDays = durationDays;
    }

    public int Id { get; }

    public User User { get; }

    public Equipment Equipment { get; }

    /// <summary>Data i godzina wypożyczenia.</summary>
    public DateTime RentStart { get; }

    /// <summary>Okres wypożyczenia w dniach.</summary>
    public int DurationDays { get; }

    /// <summary>Termin zwrotu.</summary>
    public DateTime DueDate => RentStart.AddDays(DurationDays);

    /// <summary>Data i godzina zwrotu (null, gdy zwrot nie nastąpił).</summary>
    public DateTime? ReturnedAt { get; private set; }

    /// <summary>Kara za opóźnienie (0, gdy zwrot był terminowy).</summary>
    public decimal Penalty { get; private set; }

    public bool IsReturned => ReturnedAt.HasValue;

    /// <summary>Czy wypożyczenie jest aktywne i po terminie zwrotu.</summary>
    public bool IsOverdue(DateTime now) => !IsReturned && now > DueDate;

    /// <summary>Czy zwrot nastąpił w terminie (nie później niż do <see cref="DueDate"/>).</summary>
    public bool WasReturnedOnTime() => IsReturned && ReturnedAt!.Value <= DueDate;

    /// <summary>
    /// Zamknięcie wypożyczenia (zwrot). Kara jest wyliczana poza tym obiektem
    /// (w serwisie, na podstawie polityki kar) i tu tylko zarejestrowywana.
    /// </summary>
    public void CompleteReturn(DateTime returnAt, decimal penalty)
    {
        if (IsReturned)
            throw new Exceptions.DomainException($"Wypożyczenie #{Id} zostało już zwrócone.");

        if (returnAt < RentStart)
            throw new Exceptions.DomainException(
                $"Data zwrotu ({returnAt:yyyy-MM-dd HH:mm}) nie może być wcześniejsza niż data wypożyczenia ({RentStart:yyyy-MM-dd HH:mm}).");

        if (penalty < 0)
            throw new ArgumentException("Kara nie może być ujemna.", nameof(penalty));

        ReturnedAt = returnAt;
        Penalty = penalty;
    }
}
