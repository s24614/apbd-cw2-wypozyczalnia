using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Stores;

namespace WypozyczalniaSprzetu.Services;

/// <summary>
/// Serwis raportów: wyłącznie ODCZYT i podsumowania — nie modyfikuje stanu.
/// Dzięki temu raporty nie są sprzężone z logiką wypożyczeń, tylko z warstwą
/// przechowywania (stores).
/// </summary>
public sealed class ReportService
{
    private readonly IEquipmentStore _equipment;
    private readonly IUserStore _users;
    private readonly IRentalStore _rentals;
    private readonly IClock _clock;

    public ReportService(
        IEquipmentStore equipment,
        IUserStore users,
        IRentalStore rentals,
        IClock clock)
    {
        _equipment = equipment;
        _users = users;
        _rentals = rentals;
        _clock = clock;
    }

    /// <summary>Cały sprzęt z aktualnym statusem.</summary>
    public IReadOnlyList<Equipment> AllEquipment() => _equipment.All;

    /// <summary>Tylko sprzęt dostępny do wypożyczenia.</summary>
    public IReadOnlyList<Equipment> AvailableEquipment() => _equipment.Available().ToList();

    /// <summary>Aktywne wypożyczenia podanego użytkownika.</summary>
    public IReadOnlyList<Rental> ActiveRentalsOf(User user) => _rentals.ActiveFor(user).ToList();

    /// <summary>Wypożyczenia przeterminowane (stan na "teraz" zegara).</summary>
    public IReadOnlyList<Rental> OverdueRentals() => _rentals.Overdue(_clock.Now).ToList();

    /// <summary>
    /// Krótkie podsumowanie stanu wypożyczalni: liczniki sprzętu,
    /// wypożyczeń, przeterminowań oraz suma naliczonych kar.
    /// </summary>
    public string BuildSummaryReport()
    {
        var now = _clock.Now;
        var equipment = _equipment.All;
        var rentals = _rentals.All;
        var active = rentals.Where(r => !r.IsReturned).ToList();
        var overdue = rentals.Where(r => r.IsOverdue(now)).ToList();
        var penalties = rentals.Where(r => r.IsReturned).Sum(r => r.Penalty);

        var lines = new List<string>
        {
            $"Data raportu: {now:yyyy-MM-dd HH:mm}",
            string.Empty,
            "SPRZĘT:",
            $"  łącznie:            {equipment.Count}",
            $"  dostępny:           {equipment.Count(e => e.Status == EquipmentStatus.Available)}",
            $"  w użyciu:           {equipment.Count(e => e.Status == EquipmentStatus.InUse)}",
            $"  niedostępny:        {equipment.Count(e => e.Status == EquipmentStatus.Unavailable)}",
            string.Empty,
            "UŻYTKOWNICY:",
            $"  łącznie:            {_users.All.Count}",
            $"  studenci:           {_users.All.Count(u => u.Type == UserType.Student)}",
            $"  pracownicy:         {_users.All.Count(u => u.Type == UserType.Employee)}",
            string.Empty,
            "WYPOŻYCZENIA:",
            $"  łącznie:            {rentals.Count}",
            $"  aktywne:            {active.Count}",
            $"  zwrotów terminowych: {rentals.Count(r => r.WasReturnedOnTime())}",
            $"  zwrotów z opóźnieniem: {rentals.Count(r => r.IsReturned && !r.WasReturnedOnTime())}",
            $"  przeterminowane:    {overdue.Count}",
            $"  suma naliczonych kar: {penalties.ToString("0.00")} zł",
        };

        if (overdue.Count > 0)
        {
            lines.Add(string.Empty);
            lines.Add("Przeterminowane wypożyczenia:");
            foreach (var r in overdue)
            {
                var daysLate = (int)Math.Ceiling((now - r.DueDate).TotalDays);
                lines.Add($"  - #{r.Id} {r.Equipment.Name} ({r.User.FullName}) — termin {r.DueDate:yyyy-MM-dd HH:mm}, {daysLate} dni po terminie");
            }
        }

        return string.Join(Environment.NewLine, lines);
    }
}
