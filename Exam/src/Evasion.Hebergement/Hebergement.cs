namespace Evasion.Hebergement;

// Ne modifiez pas ce fichier.

public record Offre(string Hebergement, decimal PrixTotal);

// Ce que l'agence attend de tout fournisseur d'hébergement.
public interface IFournisseurHebergement
{
    IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits);
}

// Un fournisseur déjà branché, qui parle directement la langue de l'agence.
public class HebergementsPartenaires : IFournisseurHebergement
{
    public IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits) =>
        ville == "Lisbonne" ? [new Offre("Pensão Alfama", 70m * nuits)] : [];
}

// Le client : il compare les offres de tous les fournisseurs, sans savoir qui ils sont.
public class Comparateur
{
    private readonly IEnumerable<IFournisseurHebergement> _fournisseurs;

    public Comparateur(IEnumerable<IFournisseurHebergement> fournisseurs) => _fournisseurs = fournisseurs;

    public Offre? MeilleureOffre(string ville, DateOnly arrivee, int nuits) =>
        _fournisseurs
            .SelectMany(f => f.Rechercher(ville, arrivee, nuits))
            .OrderBy(o => o.PrixTotal)
            .FirstOrDefault();
}
