namespace Evasion.Reservations;

// Écrit à la hâte : chaque guichet passe son type en texte, et Reserver choisit la réservation
// avec un switch. Pour vendre un nouveau type de transport, il faut modifier cette classe.
// À REFACTORER (partie A).
public class ServiceReservation
{
    private readonly string _type;

    public ServiceReservation(string type) => _type = type;

    public string Reserver(string destination, int voyageurs)
    {
        if (voyageurs < 1)
            throw new ArgumentOutOfRangeException(nameof(voyageurs), "Il faut au moins un voyageur.");

        IReservation reservation = _type switch
        {
            "vol" => new ReservationVol(destination, voyageurs),
            "hotel" => new ReservationHotel(destination, voyageurs),
            "train" => new ReservationTrain(destination, voyageurs),
            _ => throw new NotSupportedException($"Type de réservation inconnu : {_type}"),
        };
        return $"{reservation.Description} · {reservation.Prix} € · frais de dossier {reservation.FraisDossier} €";
    }
}

public class GuichetVol : ServiceReservation
{
    public GuichetVol() : base("vol") { }
}

public class GuichetHotel : ServiceReservation
{
    public GuichetHotel() : base("hotel") { }
}

public class GuichetTrain : ServiceReservation
{
    public GuichetTrain() : base("train") { }
}
