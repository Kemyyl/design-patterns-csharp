namespace Evasion.Sejours;

// Ne modifiez pas ce fichier. Un séjour ne se crée que par le ConstructeurSejour (constructeur internal).
public class Sejour
{
    internal Sejour(string destination, DateOnly depart, DateOnly retour, int voyageurs,
        string? hotel, decimal prixNuit, decimal prixTransportParVoyageur, bool assurance)
    {
        Destination = destination;
        Depart = depart;
        Retour = retour;
        Voyageurs = voyageurs;
        Hotel = hotel;
        PrixNuit = prixNuit;
        PrixTransportParVoyageur = prixTransportParVoyageur;
        Assurance = assurance;
    }

    public string Destination { get; }
    public DateOnly Depart { get; }
    public DateOnly Retour { get; }
    public int Voyageurs { get; }
    public string? Hotel { get; }
    public decimal PrixNuit { get; }
    public decimal PrixTransportParVoyageur { get; }
    public bool Assurance { get; }

    public int Nuits => Retour.DayNumber - Depart.DayNumber;

    public decimal PrixTotal =>
        PrixNuit * Nuits + PrixTransportParVoyageur * Voyageurs + (Assurance ? 25m * Voyageurs : 0m);
}
