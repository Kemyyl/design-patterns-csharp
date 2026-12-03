using Evasion.Tests;

namespace Evasion.Formules.Tests;

public class PartieD_Decorator
{
    // 7 nuits à 110 € pour 2 voyageurs : 770 €
    private static IFormule Base() => new SejourSimple("Crète", 7, 2, 110m);

    private static IFormule Option(string nom, IFormule formule) => Attendu.Creer<IFormule>(nom, formule);

    [Fact]
    public void D1_Les_options_enveloppent_n_importe_quelle_formule()
    {
        foreach (var nom in new[] { "Assurance", "Transfert", "DemiPension" })
        {
            var formule = Option(nom, Base());
            Assert.StartsWith("Séjour à Crète + ", formule.Description);
            Assert.Equal(7, formule.Nuits);
            Assert.Equal(2, formule.Voyageurs);
        }
    }

    [Fact]
    public void D2_Assurance_puis_transfert_donne_le_prix_de_l_ancienne_formule()
    {
        var formule = Option("Transfert", Option("Assurance", Base()));

        Assert.Equal("Séjour à Crète + assurance + transfert aéroport", formule.Description);
        Assert.Equal(880.80m, formule.Prix()); // 770 × 1,04 = 800,80, puis + 40 × 2
    }

    [Fact]
    public void D2_Les_classes_de_combinaison_ont_disparu() =>
        Assert.Empty(typeof(IFormule).Assembly.GetTypes().Where(t => t.Name.StartsWith("FormuleAvec")).Select(t => t.Name));

    [Fact]
    public void D2_La_demi_pension_se_combine_avec_tout_sans_nouvelle_classe()
    {
        Assert.Equal(1078m, Option("DemiPension", Base()).Prix()); // 770 + 22 × 7 × 2

        var tout = Option("DemiPension", Option("Transfert", Option("Assurance", Base())));
        Assert.Equal("Séjour à Crète + assurance + transfert aéroport + demi-pension", tout.Description);
        Assert.Equal(1188.80m, tout.Prix()); // 880,80 + 308
    }
}
