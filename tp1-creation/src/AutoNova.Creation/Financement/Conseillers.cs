using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Financement;

public record Proposition(string Client, string Financement, int DureeMois, decimal Mensualite, decimal CoutTotal);

// Partie A.1 : le créateur
public abstract class Conseiller
{
    /// <summary>La méthode de fabrique : chaque conseiller concret décide du financement créé.</summary>
    protected abstract IFinancement CreerFinancement();

    /// <summary>L'algorithme commun, non redéfinissable (méthode non virtuelle).</summary>
    public Proposition Proposer(string client, decimal montantTtc)
    {
        var financement = CreerFinancement();
        return new Proposition(client, financement.Nom, financement.DureeMois,
            financement.Mensualite(montantTtc), financement.CoutTotal(montantTtc));
    }
}

// Partie A.2 : les créateurs concrets
public class ConseillerParticulier : Conseiller
{
    protected override IFinancement CreerFinancement() => new PaiementComptant();
}

public class ConseillerSociete(IParametresVente parametres) : Conseiller
{
    private const int DureeCreditMois = 48;

    protected override IFinancement CreerFinancement() =>
        new CreditClassique(parametres.TauxCreditSociete, DureeCreditMois);
}

// Partie A.3
public class ConseillerLoa : Conseiller
{
    protected override IFinancement CreerFinancement() => new LocationAvecOptionAchat();
}
