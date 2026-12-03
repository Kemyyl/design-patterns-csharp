namespace Evasion.Sejours.Tests;

public class PartieB_Builder
{
    private static readonly DateOnly Juin1 = new(2027, 6, 1);
    private static readonly DateOnly Juin5 = new(2027, 6, 5);

    [Fact]
    public void B1_Chaque_etape_renvoie_le_constructeur()
    {
        var c = new ConstructeurSejour();

        Assert.Same(c, c.Vers("Porto"));
        Assert.Same(c, c.Du(Juin1, Juin5));
        Assert.Same(c, c.Pour(2));
        Assert.Same(c, c.AvecHotel("Casa Azul", 85m));
        Assert.Same(c, c.AvecTransport(110m));
        Assert.Same(c, c.AvecAssurance());
    }

    [Fact]
    public void B1_Un_sejour_complet_est_construit_et_chiffre()
    {
        var sejour = new ConstructeurSejour()
            .Vers("Porto").Du(Juin1, Juin5).Pour(2)
            .AvecHotel("Casa Azul", 85m).AvecTransport(110m).AvecAssurance()
            .Construire();

        Assert.Equal("Porto", sejour.Destination);
        Assert.Equal("Casa Azul", sejour.Hotel);
        Assert.Equal(4, sejour.Nuits);
        Assert.Equal(610m, sejour.PrixTotal); // 85 × 4 nuits + 110 × 2 + 25 × 2
    }

    [Fact]
    public void B2_Construire_refuse_un_sejour_incomplet_ou_incoherent()
    {
        var sansDestination = Assert.Throws<InvalidOperationException>(() =>
            new ConstructeurSejour().Du(Juin1, Juin5).Construire());
        Assert.Contains("destination", sansDestination.Message);

        var retourAvantDepart = Assert.Throws<InvalidOperationException>(() =>
            new ConstructeurSejour().Vers("Porto").Du(Juin5, Juin1).Construire());
        Assert.Contains("retour", retourAvantDepart.Message);
    }

    [Fact]
    public void B3_Le_catalogue_construit_le_week_end_a_Rome()
    {
        var sejour = CatalogueSejours.WeekEndARome(new ConstructeurSejour(), new DateOnly(2027, 3, 12));

        Assert.Equal("Rome", sejour.Destination);
        Assert.Equal(new DateOnly(2027, 3, 14), sejour.Retour);
        Assert.Equal(2, sejour.Voyageurs);
        Assert.Equal("Albergo Roma", sejour.Hotel);
        Assert.True(sejour.Assurance);
        Assert.Equal(590m, sejour.PrixTotal); // 120 × 2 nuits + 150 × 2 + 25 × 2
    }
}
