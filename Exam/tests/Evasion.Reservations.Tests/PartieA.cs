using System.Reflection;
using Evasion.Tests;

namespace Evasion.Reservations.Tests;

// Non notés : ils passent dès le départ et doivent rester verts pendant tout le refactoring.
public class NonRegression_PartieA
{
    [Fact]
    public void Un_vol() =>
        Assert.Equal("Vol pour Lisbonne · 2 voyageur(s) · 378 € · frais de dossier 25 €",
            new GuichetVol().Reserver("Lisbonne", 2));

    [Fact]
    public void Un_hotel() =>
        Assert.Equal("Hôtel à Lisbonne · 2 voyageur(s) · 190 € · frais de dossier 10 €",
            new GuichetHotel().Reserver("Lisbonne", 2));

    [Fact]
    public void Un_train() =>
        Assert.Equal("Train pour Lyon · 3 voyageur(s) · 192 € · frais de dossier 0 €",
            new GuichetTrain().Reserver("Lyon", 3));
}

public class PartieA_FactoryMethod
{
    [Fact]
    public void A1_ServiceReservation_est_abstraite() =>
        Assert.True(typeof(ServiceReservation).IsAbstract,
            "ServiceReservation doit être abstraite : ce sont ses sous-classes qui choisissent la réservation.");

    [Fact]
    public void A1_La_methode_de_fabrique_est_abstraite_protegee_et_renvoie_une_IReservation()
    {
        var fabriques = typeof(ServiceReservation)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
            .Where(m => m.IsAbstract && m.ReturnType == typeof(IReservation))
            .ToList();

        Assert.True(fabriques.Count == 1,
            "ServiceReservation doit déclarer une (et une seule) méthode abstraite qui renvoie une IReservation.");
        Assert.True(fabriques[0].IsFamily, $"{fabriques[0].Name} doit être protected : Reserver l'appelle, chaque guichet la redéfinit.");
    }

    [Fact]
    public void A2_Le_type_n_est_plus_passe_en_texte()
    {
        var constructeurs = typeof(ServiceReservation)
            .GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        Assert.DoesNotContain(constructeurs, c => c.GetParameters().Any(p => p.ParameterType == typeof(string)));
    }

    [Fact]
    public void A3_Le_ferry_s_ajoute_par_de_nouvelles_classes()
    {
        Assert.True(typeof(IReservation).IsAssignableFrom(Attendu.Classe<IReservation>("ReservationFerry")),
            "ReservationFerry doit implémenter IReservation.");

        var guichet = Attendu.Creer<ServiceReservation>("GuichetFerry");

        Assert.Equal("Ferry pour Bastia · 2 voyageur(s) · 144 € · frais de dossier 15 €", guichet.Reserver("Bastia", 2));
    }
}
