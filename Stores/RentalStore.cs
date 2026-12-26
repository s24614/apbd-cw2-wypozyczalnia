using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Exceptions;

namespace WypozyczalniaSprzetu.Stores;

/// <summary>In-memory implementacja <see cref="IRentalStore"/>.</summary>
public sealed class RentalStore : IRentalStore
{
    private readonly List<Rental> _rentals = new();

    public IReadOnlyList<Rental> All => _rentals;

    public void Add(Rental rental) => _rentals.Add(rental);

    public Rental GetById(int id)
        => _rentals.FirstOrDefault(r => r.Id == id)
           ?? throw new EntityNotFoundException("wypożyczenie", id);

    public IEnumerable<Rental> ActiveFor(User user)
        => _rentals.Where(r => !r.IsReturned && ReferenceEquals(r.User, user));

    public IEnumerable<Rental> Overdue(DateTime now)
        => _rentals.Where(r => r.IsOverdue(now));

    public IEnumerable<Rental> Active()
        => _rentals.Where(r => !r.IsReturned);
}
