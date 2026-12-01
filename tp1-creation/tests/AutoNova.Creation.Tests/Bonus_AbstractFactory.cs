namespace AutoNova.Creation.Tests;

public class Bonus_AbstractFactory
{
    [Theory]
    [InlineData("France", "Aster E", "29880,00 €")]
    [InlineData("France", "Zip", "4188,00 €")]
    [InlineData("Suisse", "Aster E", "CHF 26916.90")]
    [InlineData("Suisse", "Zip", "CHF 3772.69")]
    public void Bonus_La_vitrine_affiche_le_prix_TTC_du_marche(string pays, string modele, string attendu)
    {
        IMarche marche = pays == "France" ? new MarcheFrance() : new MarcheSuisse();
        var vehicule = modele == "Zip" ? Catalogue.Zip : Catalogue.AsterE;

        Assert.Equal(attendu, new Vitrine(marche).PrixAffiche(vehicule));
    }
}
