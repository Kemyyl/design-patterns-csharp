namespace Evasion.Reservations;

// Ne modifiez pas ce fichier.

public interface IReservation
{
    string Description { get; }
    decimal Prix { get; }
    decimal FraisDossier { get; }
}

public class ReservationVol : IReservation
{
    private readonly string _destination;
    private readonly int _voyageurs;

    public ReservationVol(string destination, int voyageurs)
    {
        _destination = destination;
        _voyageurs = voyageurs;
    }

    public string Description => $"Vol pour {_destination} · {_voyageurs} voyageur(s)";
    public decimal Prix => 189m * _voyageurs;
    public decimal FraisDossier => 25m;
}

public class ReservationHotel : IReservation
{
    private readonly string _destination;
    private readonly int _voyageurs;

    public ReservationHotel(string destination, int voyageurs)
    {
        _destination = destination;
        _voyageurs = voyageurs;
    }

    public string Description => $"Hôtel à {_destination} · {_voyageurs} voyageur(s)";
    public decimal Prix => 95m * _voyageurs;
    public decimal FraisDossier => 10m;
}

public class ReservationTrain : IReservation
{
    private readonly string _destination;
    private readonly int _voyageurs;

    public ReservationTrain(string destination, int voyageurs)
    {
        _destination = destination;
        _voyageurs = voyageurs;
    }

    public string Description => $"Train pour {_destination} · {_voyageurs} voyageur(s)";
    public decimal Prix => 64m * _voyageurs;
    public decimal FraisDossier => 0m;
}
