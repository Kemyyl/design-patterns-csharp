namespace AutoNova.Structure.Tarifs;

public interface IServiceTarifs
{
    decimal PrixDuJour(string modele);
}

/// <summary>Le sujet réel : le service distant du constructeur, lent et facturé à l'appel.</summary>
public class ServiceTarifsConstructeur : IServiceTarifs
{
    public int NombreAppels { get; private set; }

    public decimal PrixDuJour(string modele)
    {
        NombreAppels++;
        return modele switch
        {
            "Aster E" => 24_900m,
            "Volt" => 31_500m,
            "Lynx" => 18_900m,
            _ => throw new KeyNotFoundException(modele),
        };
    }
}

// Bonus : le proxy cache. Même interface que le sujet réel : le client ne voit pas la différence.
public class ProxyTarifsEnCache(IServiceTarifs reel, TimeProvider horloge) : IServiceTarifs
{
    public static readonly TimeSpan Validite = TimeSpan.FromHours(1);

    private readonly Dictionary<string, (decimal Prix, DateTimeOffset ObtenuLe)> _cache = [];

    public decimal PrixDuJour(string modele)
    {
        var maintenant = horloge.GetUtcNow();

        if (_cache.TryGetValue(modele, out var entree) && maintenant - entree.ObtenuLe < Validite)
            return entree.Prix;

        var prix = reel.PrixDuJour(modele);
        _cache[modele] = (prix, maintenant);
        return prix;
    }
}
