namespace Evasion.Vols;

// Partie E : complétez le vol. Il prévient ses abonnés d'un retard sans savoir qui ils sont :
// il ne connaît que IObservateurVol.
public class Vol
{
    private readonly List<IObservateurVol> _abonnes = [];

    public Vol(string numero, TimeOnly heurePrevue)
    {
        Numero = numero;
        HeurePrevue = heurePrevue;
    }

    public string Numero { get; }
    public TimeOnly HeurePrevue { get; }

    // S'abonner deux fois ne donne qu'une notification.
    public void Abonner(IObservateurVol observateur) => throw new NotImplementedException();

    public void Desabonner(IObservateurVol observateur) => throw new NotImplementedException();

    // Prévient chaque abonné avec un RetardVol (numéro, minutes, nouvelle heure = heure prévue + minutes).
    // Aucune notification si minutes vaut 0 ou moins.
    public void AnnoncerRetard(int minutes) => throw new NotImplementedException();
}
