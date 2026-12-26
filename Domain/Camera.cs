namespace WypozyczalniaSprzetu.Domain;

/// <summary>Aparat fotograficzny — sprzęt z liczbą megapikseli i wsparciem dla 4K.</summary>
public sealed class Camera : Equipment
{
    public Camera(int id, string name, int megapixels, bool supports4K) : base(id, name)
    {
        if (megapixels <= 0)
            throw new ArgumentException("Liczba megapikseli musi być większa od zera.", nameof(megapixels));

        Megapixels = megapixels;
        Supports4K = supports4K;
    }

    /// <summary>Liczba megapikseli.</summary>
    public int Megapixels { get; }

    /// <summary>Czy aparat nagrywa w 4K.</summary>
    public bool Supports4K { get; }

    public override string ModelDescription =>
        $"aparat, {Megapixels} MP, nagrywanie 4K: {(Supports4K ? "tak" : "nie")}";
}
