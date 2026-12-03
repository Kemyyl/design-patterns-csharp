using System.Reflection;
using System.Runtime.ExceptionServices;
using Xunit.Sdk;

namespace Evasion.Tests;

// Retrouve par leur nom les classes que vous devez créer. Le projet de tests compile ainsi dès le
// départ ; tant qu'une classe manque, le test échoue avec un message qui dit quoi faire.
// Ne modifiez pas ce fichier.
public static class Attendu
{
    public static Type Classe<TDuProjet>(string nom) =>
        typeof(TDuProjet).Assembly.GetTypes().FirstOrDefault(t => t.Name == nom)
        ?? throw new XunitException($"Classe « {nom} » introuvable dans le projet {typeof(TDuProjet).Assembly.GetName().Name} : créez-la.");

    public static T Creer<T>(string nom, params object[] arguments) where T : class
    {
        var type = Classe<T>(nom);
        if (!typeof(T).IsAssignableFrom(type))
            throw new XunitException($"« {nom} » doit implémenter ou hériter de {typeof(T).Name}.");
        if (type.IsAbstract)
            throw new XunitException($"« {nom} » ne doit pas être abstraite.");
        try
        {
            return (T)Activator.CreateInstance(type, arguments)!;
        }
        catch (MissingMethodException)
        {
            var attendus = string.Join(", ", arguments.Select(a => a.GetType().Name));
            throw new XunitException($"« {nom} » doit avoir un constructeur public qui reçoit ({attendus}).");
        }
        catch (TargetInvocationException e) when (e.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }
}
