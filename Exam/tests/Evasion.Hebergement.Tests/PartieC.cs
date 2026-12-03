using Evasion.Hebergement.Externe;
using Evasion.Tests;

namespace Evasion.Hebergement.Tests;

public class PartieC_Adapter
{
    private static readonly DateOnly Mai10 = new(2027, 5, 10);

    private static IFournisseurHebergement Hotelio(bool enPanne = false) =>
        Attendu.Creer<IFournisseurHebergement>("AdaptateurHotelio", new HotelioClient(enPanne));

    [Fact]
    public void C1_AdaptateurHotelio_est_un_fournisseur_de_l_agence() =>
        Assert.NotNull(Hotelio());

    [Fact]
    public void C2_Les_offres_Hotelio_sont_traduites_en_offres_de_l_agence()
    {
        var offres = Hotelio().Rechercher("Lisbonne", Mai10, 3);

        Assert.Equal([new Offre("Hotel Tejo", 193.50m), new Offre("Lisboa Palace", 567m)], offres);
    }

    [Fact]
    public void C3_Une_panne_Hotelio_donne_zero_offre_sans_exception() =>
        Assert.Empty(Hotelio(enPanne: true).Rechercher("Lisbonne", Mai10, 3));

    [Fact]
    public void C3_Le_comparateur_trouve_la_meilleure_offre_tous_fournisseurs_confondus()
    {
        var comparateur = new Comparateur([new HebergementsPartenaires(), Hotelio()]);

        Assert.Equal(new Offre("Hotel Tejo", 193.50m), comparateur.MeilleureOffre("Lisbonne", Mai10, 3));
        Assert.Equal(new Offre("Pensão Alfama", 210m),
            new Comparateur([new HebergementsPartenaires(), Hotelio(enPanne: true)]).MeilleureOffre("Lisbonne", Mai10, 3));
    }
}
