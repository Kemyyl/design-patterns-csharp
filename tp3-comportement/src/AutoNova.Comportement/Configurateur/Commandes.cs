namespace AutoNova.Comportement.Configurateur;

/// <summary>La commande (fournie).</summary>
public interface ICommande
{
    string Libelle { get; }
    void Executer();
    void Annuler();
}

// Partie B.1 : les commandes concrètes

public class AjouterOption(Configuration config, string option) : ICommande
{
    public string Libelle => $"Ajouter {option}";

    public void Executer()
    {
        if (config.Contient(option))
            throw new InvalidOperationException($"L'option {option} est déjà présente.");
        config.Ajouter(option);
    }

    // L'inverse se déduit des paramètres : pas d'état à mémoriser.
    public void Annuler() => config.Retirer(option);
}

public class RetirerOption(Configuration config, string option) : ICommande
{
    private int _position = -1;

    public string Libelle => $"Retirer {option}";

    public void Executer()
    {
        var position = config.PositionDe(option);
        if (position < 0)
            throw new InvalidOperationException($"L'option {option} est absente.");
        _position = position;
        config.Retirer(option);
    }

    public void Annuler() => config.Inserer(_position, option);
}

public class ChangerCouleur(Configuration config, string couleur) : ICommande
{
    private string _couleurPrecedente = "";

    public string Libelle => $"Couleur {couleur}";

    public void Executer()
    {
        _couleurPrecedente = config.Couleur;
        config.Couleur = couleur;
    }

    public void Annuler() => config.Couleur = _couleurPrecedente;
}

// Partie B.3 : la macro-commande (Command + Composite)
public class MacroCommande(string libelle, params ICommande[] commandes) : ICommande
{
    public string Libelle => libelle;

    public void Executer()
    {
        var faites = new Stack<ICommande>();
        try
        {
            foreach (var commande in commandes)
            {
                commande.Executer();
                faites.Push(commande);
            }
        }
        catch
        {
            // Tout ou rien : on défait ce qui a déjà été fait, de la plus récente à la plus ancienne.
            while (faites.TryPop(out var commande))
                commande.Annuler();
            throw;
        }
    }

    public void Annuler()
    {
        for (var i = commandes.Length - 1; i >= 0; i--)
            commandes[i].Annuler();
    }
}

// Bonus : l'inverse ne se calcule pas, on mémorise tout l'état (Memento).
public class Reinitialiser(Configuration config) : ICommande
{
    private IInstantane? _sauvegarde;

    public string Libelle => "Réinitialiser";

    public void Executer()
    {
        _sauvegarde = config.Sauvegarder();
        config.Couleur = "blanc";
        config.ViderOptions();
    }

    public void Annuler()
    {
        if (_sauvegarde is not null)
            config.Restaurer(_sauvegarde);
    }
}
