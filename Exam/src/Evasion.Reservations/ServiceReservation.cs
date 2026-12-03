namespace Evasion.Reservations;

public abstract class ServiceReservation
{
    protected abstract IReservation CreerReservation(string destination, int voyageurs);

    public string Reserver(string destination, int voyageurs)
    {
        if (voyageurs < 1)
            throw new ArgumentOutOfRangeException(nameof(voyageurs), "Il faut au moins un voyageur.");

        IReservation reservation = CreerReservation(destination, voyageurs);
        return $"{reservation.Description} · {reservation.Prix} € · frais de dossier {reservation.FraisDossier} €";
    }
}

public class GuichetVol : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs) =>
        new ReservationVol(destination, voyageurs);
}

public class GuichetHotel : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs) =>
        new ReservationHotel(destination, voyageurs);
}

public class GuichetTrain : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs) =>
        new ReservationTrain(destination, voyageurs);
}
