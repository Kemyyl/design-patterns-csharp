namespace Evasion.Formules;

// Ne modifiez pas ce fichier.

public interface IFormule
{
    string Description { get; }
    int Nuits { get; }
    int Voyageurs { get; }
    decimal Prix();
}

// Le séjour de base, sans option.
public class SejourSimple : IFormule
{
    private readonly string _destination;
    private readonly decimal _prixParNuit;

    public SejourSimple(string destination, int nuits, int voyageurs, decimal prixParNuit)
    {
        _destination = destination;
        Nuits = nuits;
        Voyageurs = voyageurs;
        _prixParNuit = prixParNuit;
    }

    public virtual string Description => $"Séjour à {_destination}";
    public int Nuits { get; }
    public int Voyageurs { get; }
    public virtual decimal Prix() => _prixParNuit * Nuits;
}
