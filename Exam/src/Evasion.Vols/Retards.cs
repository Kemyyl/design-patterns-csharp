using System.Globalization;

namespace Evasion.Vols;

// Ne modifiez pas ce fichier.

public record RetardVol(string Numero, int Minutes, TimeOnly NouvelleHeure)
{
    // « 10h15 » : utilisez-la dans les messages
    public string HeureAffichee => NouvelleHeure.ToString("HH'h'mm", CultureInfo.InvariantCulture);
}

// Ce que doit savoir faire tout service qui veut être prévenu d'un retard.
public interface IObservateurVol
{
    void SurRetard(RetardVol retard);
}

// Envoi de SMS (simulé : les messages sont gardés dans Envoyes).
public class Messagerie
{
    public List<string> Envoyes { get; } = [];

    public void Envoyer(string telephone, string texte) => Envoyes.Add($"{telephone} : {texte}");
}
