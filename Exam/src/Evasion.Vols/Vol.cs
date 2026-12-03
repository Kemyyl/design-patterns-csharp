namespace Evasion.Vols;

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

    public void Abonner(IObservateurVol observateur)
    {
        if (!_abonnes.Contains(observateur))
            _abonnes.Add(observateur);
    }

    public void Desabonner(IObservateurVol observateur) => _abonnes.Remove(observateur);

    public void AnnoncerRetard(int minutes)
    {
        if (minutes <= 0) return;
        var retard = new RetardVol(Numero, minutes, HeurePrevue.AddMinutes(minutes));
        foreach (var abonne in _abonnes)
            abonne.SurRetard(retard);
    }
}
