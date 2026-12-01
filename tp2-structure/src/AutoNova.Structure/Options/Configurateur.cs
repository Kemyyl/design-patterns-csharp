namespace AutoNova.Structure.Options;

// Partie B.4 : appliquer les options choisies sur le site, à partir de leurs codes
public static class Configurateur
{
    private static readonly Dictionary<string, Func<IVehicule, IVehicule>> Options = new()
    {
        ["GPS"] = v => new Gps(v),
        ["TOIT"] = v => new ToitOuvrant(v),
        ["ATT"] = v => new Attelage(v),
        ["GAR5"] = v => new ExtensionGarantie(v),
    };

    public static IVehicule Appliquer(IVehicule vehicule, IEnumerable<string> codes) =>
        codes.Aggregate(vehicule, (resultat, code) =>
            Options.TryGetValue(code, out var appliquer)
                ? appliquer(resultat)
                : throw new ArgumentException($"Code d'option inconnu : {code}", nameof(codes)));
}
