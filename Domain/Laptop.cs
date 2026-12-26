namespace WypozyczalniaSprzetu.Domain;

/// <summary>Laptop — sprzęt z pamięcią RAM i liczbą rdzeni CPU.</summary>
public sealed class Laptop : Equipment
{
    public Laptop(int id, string name, int ramGb, int cpuCores) : base(id, name)
    {
        if (ramGb <= 0)
            throw new ArgumentException("RAM musi być większy od zera.", nameof(ramGb));
        if (cpuCores <= 0)
            throw new ArgumentException("Liczba rdzeni CPU musi być większa od zera.", nameof(cpuCores));

        RamGb = ramGb;
        CpuCores = cpuCores;
    }

    /// <summary>Pamięć RAM w gigabajtach.</summary>
    public int RamGb { get; }

    /// <summary>Liczba rdzeni CPU.</summary>
    public int CpuCores { get; }

    public override string ModelDescription => $"laptop, RAM: {RamGb} GB, rdzenie CPU: {CpuCores}";
}
