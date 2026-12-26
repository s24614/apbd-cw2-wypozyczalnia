namespace WypozyczalniaSprzetu.Domain;

/// <summary>Projektor — sprzęt o jasności (lumeny) i rozdzielczości.</summary>
public sealed class Projector : Equipment
{
    public Projector(int id, string name, int lumens, string resolution) : base(id, name)
    {
        if (lumens <= 0)
            throw new ArgumentException("Jasność (lumeny) musi być większa od zera.", nameof(lumens));
        if (string.IsNullOrWhiteSpace(resolution))
            throw new ArgumentException("Rozdzielczość nie może być pusta.", nameof(resolution));

        Lumens = lumens;
        Resolution = resolution;
    }

    /// <summary>Jasność w lumenach.</summary>
    public int Lumens { get; }

    /// <summary>Rozdzielczość (np. "1920x1080").</summary>
    public string Resolution { get; }

    public override string ModelDescription => $"projektor, jasność: {Lumens} lm, rozdzielczość: {Resolution}";
}
