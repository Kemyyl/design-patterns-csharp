using Stripo.Api;

namespace AutoNova.Structure.Paiement;

// Partie A.2 : adapte StripoGateway (requête/réponse, montant en double, statut texte) à IServicePaiement.
public class AdaptateurStripo(StripoGateway stripo) : IServicePaiement
{
    private const string StatutSucces = "succeeded";

    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        // Conversion decimal -> double à la frontière seulement, au dernier moment, arrondie au centime.
        var montant = (double)Math.Round(montantEuros, 2);
        var reponse = stripo.CreateCharge(new ChargeRequest(montant, moyen, "Commande AutoNova"));

        return reponse.Status == StatutSucces
            ? new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté")
            : new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé ({reponse.FailureCode})");
    }
}
