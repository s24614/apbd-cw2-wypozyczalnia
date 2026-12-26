using WypozyczalniaSprzetu.Factories;
using WypozyczalniaSprzetu.Services;
using WypozyczalniaSprzetu.Stores;

namespace WypozyczalniaSprzetu;

/// <summary>
/// Korzeń kompozycji (composition root) — jedyny punkt, w którym składane są
/// konkretne implementacje: sklepy, fabryki, zegar, serwis. Reszta kodu
/// zależy od abstrakcji (interfejsów), a nie od tej klasy.
/// </summary>
public sealed class WypozyczalniaApp
{
    public IEquipmentStore Equipment { get; }
    public IUserStore Users { get; }
    public IRentalStore Rentals { get; }
    public EquipmentFactory EquipmentFactory { get; }
    public UserFactory UserFactory { get; }
    public RentalService RentalService { get; }
    public ReportService Reports { get; }
    public IClock Clock { get; }

    private WypozyczalniaApp(
        IEquipmentStore equipment,
        IUserStore users,
        IRentalStore rentals,
        EquipmentFactory equipmentFactory,
        UserFactory userFactory,
        RentalService rentalService,
        ReportService reportService,
        IClock clock)
    {
        Equipment = equipment;
        Users = users;
        Rentals = rentals;
        EquipmentFactory = equipmentFactory;
        UserFactory = userFactory;
        RentalService = rentalService;
        Reports = reportService;
        Clock = clock;
    }

    /// <summary>
    /// Tworzy w pełni złożoną aplikację.
    /// <paramref name="clock"/> domyślnie to zegar systemowy; scenariusz
    /// demonstracyjny podaje <see cref="FakeClock"/>, by symulować upływ czasu.
    /// </summary>
    public static WypozyczalniaApp Create(IClock? clock = null)
    {
        var equipment = new EquipmentStore();
        var users = new UserStore();
        var rentals = new RentalStore();
        var resolvedClock = clock ?? new SystemClock();

        return new WypozyczalniaApp(
            equipment,
            users,
            rentals,
            new EquipmentFactory(),
            new UserFactory(),
            new RentalService(equipment, users, rentals, resolvedClock),
            new ReportService(equipment, users, rentals, resolvedClock),
            resolvedClock);
    }
}
