using System.Globalization;
using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Marches;

/// <summary>Produit abstrait : la façon d'afficher un prix sur un marché.</summary>
public interface IFormatPrix
{
    string Formater(decimal montant);
}

/// <summary>La fabrique abstraite : un marché crée une famille de produits cohérents.</summary>
public interface IMarche
{
    IParametresVente CreerParametres();
    IFormatPrix CreerFormatPrix();
}

// ----- Famille France -----

public class ParametresVenteFrance : IParametresVente
{
    public decimal TauxTva => 0.20m;
    public decimal TauxCreditSociete => 0.049m;
}

public class FormatPrixEuro : IFormatPrix
{
    private static readonly CultureInfo Francais = CultureInfo.GetCultureInfo("fr-FR");

    // Pas de séparateur de milliers : "29880,00 €"
    public string Formater(decimal montant) => $"{montant.ToString("0.00", Francais)} €";
}

public class MarcheFrance : IMarche
{
    public IParametresVente CreerParametres() => new ParametresVenteFrance();
    public IFormatPrix CreerFormatPrix() => new FormatPrixEuro();
}

// ----- Famille Suisse -----

public class ParametresVenteSuisse : IParametresVente
{
    public decimal TauxTva => 0.081m;
    public decimal TauxCreditSociete => 0.049m;
}

public class FormatPrixFranc : IFormatPrix
{
    public string Formater(decimal montant) => $"CHF {montant.ToString("0.00", CultureInfo.InvariantCulture)}";
}

public class MarcheSuisse : IMarche
{
    public IParametresVente CreerParametres() => new ParametresVenteSuisse();
    public IFormatPrix CreerFormatPrix() => new FormatPrixFranc();
}

// ----- Client -----

/// <summary>Le client : il ne connaît que la fabrique abstraite et les produits abstraits.</summary>
public class Vitrine(IMarche marche)
{
    private readonly IParametresVente _parametres = marche.CreerParametres();
    private readonly IFormatPrix _format = marche.CreerFormatPrix();

    public string PrixAffiche(Modele modele) =>
        _format.Formater(Math.Round(modele.PrixHt * (1 + _parametres.TauxTva), 2));
}
