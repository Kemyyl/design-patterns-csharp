namespace Evasion.Vols;

public class NotificationVoyageur : IObservateurVol
{
    private readonly string _telephone;
    private readonly Messagerie _messagerie;

    public NotificationVoyageur(string telephone, Messagerie messagerie)
    {
        _telephone = telephone;
        _messagerie = messagerie;
    }

    public void SurRetard(RetardVol retard) =>
        _messagerie.Envoyer(_telephone, $"Vol {retard.Numero} retardé de {retard.Minutes} min, nouveau départ à {retard.HeureAffichee}");
}

public class AssuranceRetard : IObservateurVol
{
    public List<string> Dossiers { get; } = [];

    public void SurRetard(RetardVol retard)
    {
        if (retard.Minutes >= 180)
            Dossiers.Add($"{retard.Numero} : {retard.Minutes} min");
    }
}
