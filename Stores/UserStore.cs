using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Exceptions;

namespace WypozyczalniaSprzetu.Stores;

/// <summary>In-memory implementacja <see cref="IUserStore"/>.</summary>
public sealed class UserStore : IUserStore
{
    private readonly List<User> _users = new();

    public IReadOnlyList<User> All => _users;

    public void Add(User user) => _users.Add(user);

    public User GetById(int id)
        => _users.FirstOrDefault(u => u.Id == id)
           ?? throw new EntityNotFoundException("użytkownika", id);
}
