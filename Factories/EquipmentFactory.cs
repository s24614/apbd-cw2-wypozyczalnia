using WypozyczalniaSprzetu.Domain;

namespace WypozyczalniaSprzetu.Factories;

/// <summary>
/// Miejsce powstawania egzemplarzy sprzętu. Fabryka nadaje id
/// generowany przez system, dzięki czemu reszta kodu nie musi
/// (i nie może) znać strategii nadawania identyfikatorów.
/// </summary>
public sealed class EquipmentFactory
{
    private readonly IdGenerator _idGenerator;

    public EquipmentFactory(IdGenerator? idGenerator = null)
    {
        _idGenerator = idGenerator ?? new IdGenerator();
    }

    public Laptop CreateLaptop(string name, int ramGb, int cpuCores)
        => new(_idGenerator.Next(), name, ramGb, cpuCores);

    public Projector CreateProjector(string name, int lumens, string resolution)
        => new(_idGenerator.Next(), name, lumens, resolution);

    public Camera CreateCamera(string name, int megapixels, bool supports4K)
        => new(_idGenerator.Next(), name, megapixels, supports4K);
}
