namespace Evasion.Vols.Tests;

public class PartieE_Observer
{
    private sealed class Espion : IObservateurVol
    {
        public List<RetardVol> Recus { get; } = [];
        public void SurRetard(RetardVol retard) => Recus.Add(retard);
    }

    private static Vol Af1234() => new("AF1234", new TimeOnly(9, 30));

    [Fact]
    public void E1_Un_abonne_est_prevenu_du_retard()
    {
        var vol = Af1234();
        var espion = new Espion();
        vol.Abonner(espion);

        vol.AnnoncerRetard(45);

        Assert.Equal([new RetardVol("AF1234", 45, new TimeOnly(10, 15))], espion.Recus);
    }

    [Fact]
    public void E1_Abonnement_double_desabonnement_et_retard_nul()
    {
        var vol = Af1234();
        var espion = new Espion();
        vol.Abonner(espion);
        vol.Abonner(espion);

        vol.AnnoncerRetard(0);
        vol.AnnoncerRetard(20);
        Assert.Single(espion.Recus);

        vol.Desabonner(espion);
        vol.AnnoncerRetard(30);
        Assert.Single(espion.Recus);
    }

    [Fact]
    public void E2_Le_voyageur_recoit_un_SMS()
    {
        var vol = Af1234();
        var messagerie = new Messagerie();
        vol.Abonner(new NotificationVoyageur("06 12 34 56 78", messagerie));

        vol.AnnoncerRetard(45);

        Assert.Equal(["06 12 34 56 78 : Vol AF1234 retardé de 45 min, nouveau départ à 10h15"], messagerie.Envoyes);
    }

    [Fact]
    public void E2_L_assurance_n_ouvre_un_dossier_qu_a_partir_de_3_heures()
    {
        var vol = Af1234();
        var assurance = new AssuranceRetard();
        vol.Abonner(assurance);

        vol.AnnoncerRetard(120);
        Assert.Empty(assurance.Dossiers);

        vol.AnnoncerRetard(180);
        Assert.Equal(["AF1234 : 180 min"], assurance.Dossiers);
    }
}
