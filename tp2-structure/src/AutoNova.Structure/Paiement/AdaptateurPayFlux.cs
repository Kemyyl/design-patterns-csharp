using PayFlux.Sdk;

namespace AutoNova.Structure.Paiement;

// Partie A.1 : adapte PayFluxClient (montant en centimes, code entier, exception) à IServicePaiement.
public class AdaptateurPayFlux(PayFluxClient payFlux) : IServicePaiement
{
    private const string Devise = "EUR";
    private const int CodeAccepte = 0;
    private const int CodePlafondDepasse = 51;

    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        // Conversion euros -> centimes en decimal, sans perte, puis arrondi bancaire explicite.
        var centimes = (long)Math.Round(montantEuros * 100m, MidpointRounding.AwayFromZero);

        int code;
        try
        {
            code = payFlux.Debit(moyen, centimes, Devise);
        }
        catch (PayFluxException)
        {
            return new ResultatPaiement(StatutPaiement.Indisponible, "Service de paiement indisponible");
        }

        return code switch
        {
            CodeAccepte => new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté"),
            CodePlafondDepasse => new ResultatPaiement(StatutPaiement.Refuse, "Plafond de la carte dépassé"),
            _ => new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé (code {code})"),
        };
    }
}
