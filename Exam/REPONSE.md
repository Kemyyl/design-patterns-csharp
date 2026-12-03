# Réponses — Design Patterns

## Question 1 — Factory Method

Dans le code de départ, pour ajouter le ferry il fallait modifier `ServiceReservation` (ajouter un case dans le switch). Dans ma version, on crée juste deux nouvelles classes `ReservationFerry` et `GuichetFerry`, sans toucher à `ServiceReservation`.

Le principe respecté est l'OCP (Open/Closed) : on peut ajouter un nouveau type de réservation sans modifier ce qui existait déja.

La limite : la signature `CreerReservation(string destination, int voyageurs)` est imposée à toutes les sous-classes. Si un guichet a besoin d'un paramètre en plus (ex. classe de cabine pour le ferry), il faut contourner en stockant l'info dans un champ de la sous-classe.

---

## Question 2 — Builder

Rendre le constructeur de `Sejour` public serait problématique car il a 8 paramètres. On risque de les confondre (deux `decimal`, deux `DateOnly`). Certains sont optionnels, ce qui oblige à passer des valeurs nulles ou à créer plusieurs surcharges.

Le `ConstructeurSejour` permet d'écrire `.Vers("Rome").Pour(2).AvecAssurance()`, c'est plus lisible. Les validations (destination manquante, dates incohérentes) sont toutes dans `Construire()`.

Un Builder serait inutile pour `Vol` : il n'a que deux paramètres obligatoires et rien à valider, `new Vol("AF1234", new TimeOnly(9, 30))` suffit.

---

## Question 3 — Adapter

Seul `AdaptateurHotelio` doit changer : on ajoute la conversion dollar→euro dans la formule de calcul du prix.

Les autres classes n'ont pas à changer parce que l'adaptateur isole toute la logique propre à Hotelio. `Comparateur` et `IFournisseurHebergement` ne connaissent que des `Offre` en euros, peu importe la source.

L'inconvénient de renvoyer une liste vide en cas de panne : l'erreur est silencieuse. Le comparateur donne un résultat incomplet sans que personne ne soit averti. Il vaudrait mieux logger l'exception pour qu'on puisse détecter la panne.

---

## Question 4 — Decorator

Avec l'ancien héritage, 3 options donnent 7 classes à écrire ({A}, {T}, {D}, {A+T}, {A+D}, {T+D}, {A+T+D}). Chaque nouvelle option double le nombre de classe.

Avec les décorateurs, on écrit 3 classes et on les empile : `new Assurance(new Transfert(formule))`.

`Assurance(Transfert(séjour))` et `Transfert(Assurance(séjour))` ne donnent pas le même prix parce que l'assurance applique un pourcentage. Si on applique l'assurance (+4%) avant le transfert (+80 €), la base est plus grande donc le total est plus élevé.

Pour forcer un ordre, on peut créer une méthode factory qui construit toujours les décorateurs dans le bon ordre, pour qu'on ne puisse pas les empiler dans le mauvais sens.

---

## Question 5 — Observer

Il faut créer une classe `ServiceClient` qui implémente `IObservateurVol`, et l'abonner au vol. `Vol` n'a pas besoin d'être modifié : il ne connaît que l'interface, pas les classes concrètes.

Si un abonné lance une exception dans `SurRetard`, la boucle `foreach` s'arrête et les abonnés suivants ne sont jamais prévenus.

La solution est d'encapsuler chaque appel dans un `try/catch` :

```csharp
foreach (var abonne in _abonnes)
{
    try { abonne.SurRetard(retard); }
    catch (Exception ex) { /* logger ex */ }
}
```

---

## Question 6 — Nouvelle exigence

Trois patterns suffisent :

- **Adapter** : chaque loueur a sa propre API. On crée un adaptateur par loueur qui implémente une interface commune `IFournisseurVehicule`. Le comparateur peut alors tous les interroger sans les connaître.

- **Decorator** : les options (GPS, siège enfant...) sont des décorateurs qui s'empilent sur une `ILocationVehicule` de base, sans avoir à créer une classe par combinaison.

- **Observer** : si la voiture n'est plus disponible, la location notifie ses abonnés. On crée juste `IObservateurDisponibilite`, sans toucher aux autres classes.

Aucune classe existante n'est modifiée : c'est un nouveau domaine, tout s'ajoute à côté.
