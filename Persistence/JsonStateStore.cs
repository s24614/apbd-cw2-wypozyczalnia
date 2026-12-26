using System.Text.Encodings.Web;
using System.Text.Json;
using WypozyczalniaSprzetu.Domain;
using WypozyczalniaSprzetu.Stores;

namespace WypozyczalniaSprzetu.Persistence;

/// <summary>
/// Zapis/odczyt stanu wypożyczalni do pliku JSON (opcja "dla chętnych").
///
/// Zamiast serializować graf obiektów z użyciem śledzenia referencji,
/// stan zapisujemy przez osobne DTO (spłaszczone rekordy) i na odczycie
/// odtwarzamy obiekty domenowe oraz powiązania po identyfikatorach.
/// Dzięki temu warstwa trwałości nie zależy od zmiennej między wersjami
/// API System.Text.Json do śledzenia referencji, a powiązania
/// (wypożyczenie -> użytkownik / sprzęt) są jawne i łatwe do przetestowania.
/// </summary>
public static class JsonStateStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    // ---- DTO (spłaszczone, bez referencji obiektowych) ----

    private sealed record EquipmentDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public EquipmentStatus Status { get; init; }
        public string? UnavailableReason { get; init; }
        public string Kind { get; init; } = string.Empty; // "laptop" | "projector" | "camera"
        public int? RamGb { get; init; }
        public int? CpuCores { get; init; }
        public int? Lumens { get; init; }
        public string? Resolution { get; init; }
        public int? Megapixels { get; init; }
        public bool? Supports4K { get; init; }
    }

    private sealed record UserDto
    {
        public int Id { get; init; }
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Kind { get; init; } = string.Empty; // "student" | "employee"
        public string? IndexNumber { get; init; }
        public string? Department { get; init; }
    }

    private sealed record RentalDto
    {
        public int Id { get; init; }
        public int UserId { get; init; }
        public int EquipmentId { get; init; }
        public DateTime RentStart { get; init; }
        public int DurationDays { get; init; }
        public DateTime? ReturnedAt { get; init; }
        public decimal Penalty { get; init; }
    }

    /// <summary>Klasa zawierająca pełny stan wypożyczalni (punkt serializacji).</summary>
    private sealed class StateSnapshot
    {
        public List<EquipmentDto> Equipment { get; set; } = new();
        public List<UserDto> Users { get; set; } = new();
        public List<RentalDto> Rentals { get; set; } = new();
    }

    /// <summary>Zapisuje bieżący stan do podanego pliku JSON.</summary>
    public static void Save(IEquipmentStore equipment, IUserStore users, IRentalStore rentals, string filePath)
    {
        var snapshot = new StateSnapshot
        {
            Equipment = equipment.All.Select(ToEquipmentDto).ToList(),
            Users = users.All.Select(ToUserDto).ToList(),
            Rentals = rentals.All.Select(ToRentalDto).ToList()
        };

        File.WriteAllText(filePath, JsonSerializer.Serialize(snapshot, Options));
    }

    /// <summary>
    /// Wczytuje stan z pliku JSON do podanych (pustych) sklepów.
    /// Rzuca <see cref="FileNotFoundException"/> / <see cref="JsonException"/> w razie niepowodzenia.
    /// </summary>
    public static void Load(IEquipmentStore equipment, IUserStore users, IRentalStore rentals, string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Nie znaleziono pliku z danymi: {filePath}");

        var snapshot = JsonSerializer.Deserialize<StateSnapshot>(File.ReadAllText(filePath), Options)
            ?? throw new JsonException("Plik jest pusty lub nie ma właściwego formatu.");

        // 1) Sprzęt (najpierw, bo wypożyczenia odsyłają do niego po id).
        foreach (var d in snapshot.Equipment)
            equipment.Add(FromEquipmentDto(d));

        // 2) Użytkownicy.
        foreach (var d in snapshot.Users)
            users.Add(FromUserDto(d));

        // 3) Wypożyczenia — powiązania odtwarzamy po identyfikatorach.
        foreach (var d in snapshot.Rentals)
        {
            var user = users.GetById(d.UserId);
            var equip = equipment.GetById(d.EquipmentId);
            var rental = new Rental(d.Id, user, equip, d.RentStart, d.DurationDays);
            if (d.ReturnedAt.HasValue)
                rental.CompleteReturn(d.ReturnedAt.Value, d.Penalty);
            rentals.Add(rental);
        }
    }

    // ---- mapowania: domena -> DTO ----

    private static EquipmentDto ToEquipmentDto(Equipment e) => e switch
    {
        Laptop l => new EquipmentDto
        {
            Id = l.Id, Name = l.Name, Status = l.Status, UnavailableReason = l.UnavailableReason,
            Kind = "laptop", RamGb = l.RamGb, CpuCores = l.CpuCores
        },
        Projector p => new EquipmentDto
        {
            Id = p.Id, Name = p.Name, Status = p.Status, UnavailableReason = p.UnavailableReason,
            Kind = "projector", Lumens = p.Lumens, Resolution = p.Resolution
        },
        Camera c => new EquipmentDto
        {
            Id = c.Id, Name = c.Name, Status = c.Status, UnavailableReason = c.UnavailableReason,
            Kind = "camera", Megapixels = c.Megapixels, Supports4K = c.Supports4K
        },
        _ => throw new InvalidOperationException("Nieznany typ sprzętu: " + e.GetType().Name)
    };

    private static UserDto ToUserDto(User u) => u switch
    {
        Student s => new UserDto
        {
            Id = s.Id, FirstName = s.FirstName, LastName = s.LastName,
            Kind = "student", IndexNumber = s.IndexNumber
        },
        Employee emp => new UserDto
        {
            Id = emp.Id, FirstName = emp.FirstName, LastName = emp.LastName,
            Kind = "employee", Department = emp.Department
        },
        _ => throw new InvalidOperationException("Nieznany typ użytkownika: " + u.GetType().Name)
    };

    private static RentalDto ToRentalDto(Rental r) => new()
    {
        Id = r.Id,
        UserId = r.User.Id,
        EquipmentId = r.Equipment.Id,
        RentStart = r.RentStart,
        DurationDays = r.DurationDays,
        ReturnedAt = r.ReturnedAt,
        Penalty = r.Penalty
    };

    // ---- mapowania: DTO -> domena ----

    private static Equipment FromEquipmentDto(EquipmentDto d)
    {
        Equipment e = d.Kind switch
        {
            "laptop" => new Laptop(d.Id, d.Name,
                                   d.RamGb ?? throw new JsonException("Brak pola RAM dla laptopa."),
                                   d.CpuCores ?? throw new JsonException("Brak pola rdzeni CPU dla laptopa.")),
            "projector" => new Projector(d.Id, d.Name,
                                         d.Lumens ?? throw new JsonException("Brak pola jasności dla projektora."),
                                         d.Resolution ?? throw new JsonException("Brak pola rozdzielczości dla projektora.")),
            "camera" => new Camera(d.Id, d.Name,
                                   d.Megapixels ?? throw new JsonException("Brak pola megapikseli dla aparatu."),
                                   d.Supports4K ?? throw new JsonException("Brak pola 4K dla aparatu.")),
            _ => throw new JsonException("Nieznany typ sprzętu: " + d.Kind)
        };

        RestoreEquipmentStatus(e, d);
        return e;
    }

    private static User FromUserDto(UserDto d) => d.Kind switch
    {
        "student" => new Student(d.Id, d.FirstName, d.LastName,
                                 d.IndexNumber ?? throw new JsonException("Brak numeru indeksu studenta.")),
        "employee" => new Employee(d.Id, d.FirstName, d.LastName,
                                   d.Department ?? throw new JsonException("Brak wydziału pracownika.")),
        _ => throw new JsonException("Nieznany typ użytkownika: " + d.Kind)
    };

    /// <summary>
    /// Konstruktor bazowy sprzętu zawsze startuje w stanie Available,
    /// więc odtworzony status (InUse / Unavailable) nadajemy przejściem.
    /// </summary>
    private static void RestoreEquipmentStatus(Equipment e, EquipmentDto d)
    {
        switch (d.Status)
        {
            case EquipmentStatus.InUse:
                e.MarkInUse();
                break;
            case EquipmentStatus.Unavailable:
                e.MarkUnavailable(d.UnavailableReason ?? "nieokreślony powód");
                break;
            case EquipmentStatus.Available:
            default:
                break;
        }
    }
}
