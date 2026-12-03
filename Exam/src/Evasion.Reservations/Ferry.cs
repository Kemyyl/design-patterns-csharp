namespace Evasion.Reservations;

public class ReservationFerry : IReservation
{
    private readonly string _destination;
    private readonly int _voyageurs;

    public ReservationFerry(string destination, int voyageurs)
    {
        _destination = destination;
        _voyageurs = voyageurs;
    }

    public string Description => $"Ferry pour {_destination} · {_voyageurs} voyageur(s)";
    public decimal Prix => 72m * _voyageurs;
    public decimal FraisDossier => 15m;
}

public class GuichetFerry : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs) =>
        new ReservationFerry(destination, voyageurs);
}
