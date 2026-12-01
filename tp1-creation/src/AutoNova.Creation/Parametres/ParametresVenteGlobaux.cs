namespace AutoNova.Creation.Parametres;

// Partie C.1 : Singleton thread-safe grâce à Lazy<T>.
//
// Version naïve (première étape, remplacée) :
//
//     private static ParametresVenteGlobaux? _instance;
//     public static ParametresVenteGlobaux Instance => _instance ??= new ParametresVenteGlobaux();
//
// Elle n'est pas thread-safe : voir REPONSES.md.
public sealed class ParametresVenteGlobaux : IParametresVente
{
    private static int _nombreInstancesCreees;

    // LazyThreadSafetyMode.ExecutionAndPublication (mode par défaut) : la fabrique n'est exécutée qu'une fois.
    private static readonly Lazy<ParametresVenteGlobaux> _instance = new(() => new ParametresVenteGlobaux());

    public static ParametresVenteGlobaux Instance => _instance.Value;

    /// <summary>Compteur de diagnostic, utilisé par les tests. Ne pas modifier.</summary>
    public static int NombreInstancesCreees => _nombreInstancesCreees;

    private ParametresVenteGlobaux()
    {
        Thread.Sleep(50);   // simule le chargement des paramètres depuis la base de données
        Interlocked.Increment(ref _nombreInstancesCreees);
    }

    public decimal TauxTva => 0.20m;
    public decimal TauxCreditSociete => 0.049m;
}
