namespace Evasion.Sejours;

public static class CatalogueSejours
{
    public static Sejour WeekEndARome(ConstructeurSejour constructeur, DateOnly vendredi) =>
        constructeur
            .Vers("Rome")
            .Du(vendredi, vendredi.AddDays(2))
            .Pour(2)
            .AvecHotel("Albergo Roma", 120m)
            .AvecTransport(150m)
            .AvecAssurance()
            .Construire();
}
