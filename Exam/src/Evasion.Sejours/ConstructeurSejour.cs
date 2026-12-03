namespace Evasion.Sejours;

// Partie B : complétez ce constructeur de séjours.
// Chaque étape mémorise sa valeur et renvoie le constructeur lui-même, pour enchaîner les appels :
//     new ConstructeurSejour().Vers("Porto").Du(depart, retour).Pour(2).AvecAssurance().Construire()
// Construire vérifie les règles de l'énoncé, puis crée le Sejour.
public class ConstructeurSejour
{
    // Déclarez ici les champs qui mémorisent les valeurs en cours de construction.
    // Par défaut : 1 voyageur, pas d'hôtel (prix de la nuit 0), pas de transport (0), pas d'assurance.

    public ConstructeurSejour Vers(string destination) => throw new NotImplementedException();

    public ConstructeurSejour Du(DateOnly depart, DateOnly retour) => throw new NotImplementedException();

    public ConstructeurSejour Pour(int voyageurs) => throw new NotImplementedException();

    public ConstructeurSejour AvecHotel(string nom, decimal prixNuit) => throw new NotImplementedException();

    public ConstructeurSejour AvecTransport(decimal prixParVoyageur) => throw new NotImplementedException();

    public ConstructeurSejour AvecAssurance() => throw new NotImplementedException();

    public Sejour Construire() => throw new NotImplementedException();
}
