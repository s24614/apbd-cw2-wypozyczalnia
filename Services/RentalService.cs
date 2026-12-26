using WypozyczalniaSprzetu.BusinessRules;
using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Exceptions;
using WypozyczalniaSprzetu.Factories;
using WypozyczalniaSprzetu.Stores;

namespace WypozyczalniaSprzetu.Services;

/// <summary>
/// Serwis biznesowy wypożyczalni: jedyny miejsce, w którym realizowane są
/// operacje modyfikujące stan (dodawanie, wypożyczanie, zwracanie,
/// oznaczanie niedostępności). Reguły biznesowe (limity, kara) pochodzą
/// z <see cref="BusinessRules"/> — sam serwis je egzekwuje.
/// Niepowodzenia są sygnalizowane jawno przez wyjątki domenowe.
/// </summary>
public sealed class RentalService
{
    private readonly IEquipmentStore _equipment;
    private readonly IUserStore _users;
    private readonly IRentalStore _rentals;
    private readonly IdGenerator _rentalIdGenerator;
    private readonly IClock _clock;
    private readonly LateFeePolicy _penaltyPolicy;

    public RentalService(
        IEquipmentStore equipment,
        IUserStore users,
        IRentalStore rentals,
        IClock clock,
        LateFeePolicy? penaltyPolicy = null)
    {
        _equipment = equipment;
        _users = users;
        _rentals = rentals;
        _clock = clock;
        _penaltyPolicy = penaltyPolicy ?? LateFeePolicy.Default;
        _rentalIdGenerator = new IdGenerator();
    }

    /// <summary>Dodaje użytkownika do systemu (rejestracja).</summary>
    public User AddUser(User user)
    {
        _users.Add(user);
        return user;
    }

    /// <summary>Dodaje egzemplarz sprzętu do inwentarza.</summary>
    public Equipment AddEquipment(Equipment equipment)
    {
        _equipment.Add(equipment);
        return equipment;
    }

    /// <summary>
    /// Wypożycza sprzęt na podaną liczbę dni.
    /// Blokuje: sprzęt niedostępny, przekroczenie limitu użytkownika.
    /// </summary>
    public Rental Rent(User user, Equipment equipment, int durationDays)
    {
        if (durationDays <= 0)
            throw new DomainException("Okres wypożyczenia musi być większy od zera.");

        // Reguła: niedostępny sprzęt nie może być wypożyczony.
        if (!equipment.IsAvailable)
        {
            var reason = equipment.Status == EquipmentStatus.InUse
                ? "już wypożyczony"
                : equipment.UnavailableReason ?? "nieokreślony powód";
            throw new EquipmentNotAvailableException(equipment.Name, reason);
        }

        // Reguła: limit aktywnych wypożyczeń per typ użytkownika.
        var activeCount = _rentals.ActiveFor(user).Count();
        var limit = RentalLimits.GetLimit(user.Type);
        if (activeCount >= limit)
            throw new RentalLimitExceededException(user.FullName, limit, activeCount);

        var rental = new Rental(_rentalIdGenerator.Next(), user, equipment, _clock.Now, durationDays);
        _rentals.Add(rental);
        equipment.MarkInUse();
        return rental;
    }

    /// <summary>
    /// Zwrot sprzętu z naliczeniem ewentualnej kary za opóźnienie
    /// (reguła kary: <see cref="LateFeePolicy"/>).
    /// </summary>
    public Rental ReturnRental(int rentalId)
    {
        var rental = _rentals.GetById(rentalId);
        if (rental.IsReturned)
            throw new DomainException($"Wypożyczenie #{rentalId} zostało już zwrócone.");

        var now = _clock.Now;
        var penalty = _penaltyPolicy.ComputePenalty(rental.DueDate, now);

        rental.CompleteReturn(now, penalty);
        rental.Equipment.MarkAvailable();
        return rental;
    }

    /// <summary>
    /// Oznacza sprzęt jako niedostępny (np. uszkodzenie, serwis).
    /// Nie można tego zrobić ze sprzętem, który jest aktualnie wypożyczony.
    /// </summary>
    public void MarkEquipmentUnavailable(int equipmentId, string reason)
    {
        var equipment = _equipment.GetById(equipmentId);
        equipment.MarkUnavailable(reason);
    }
}
