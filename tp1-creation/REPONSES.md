# TP 1 · Réponses

Binôme :

## Partie A · Factory Method

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Conseiller {
    <<abstract>>
    +Proposer(client, montantTtc) Proposition
    #CreerFinancement()* IFinancement
  }
  class ConseillerParticulier { #CreerFinancement() IFinancement }
  class ConseillerSociete { -IParametresVente parametres #CreerFinancement() IFinancement }
  class ConseillerLoa { #CreerFinancement() IFinancement }
  class IFinancement {
    <<interface>>
    +Nom string
    +DureeMois int
    +Mensualite(montantTtc) decimal
    +CoutTotal(montantTtc) decimal
  }
  Conseiller <|-- ConseillerParticulier
  Conseiller <|-- ConseillerSociete
  Conseiller <|-- ConseillerLoa
  IFinancement <|.. PaiementComptant
  IFinancement <|.. CreditClassique
  IFinancement <|.. LocationAvecOptionAchat
  Conseiller ..> IFinancement : utilise
  ConseillerParticulier ..> PaiementComptant : crée
  ConseillerSociete ..> CreditClassique : crée
  ConseillerLoa ..> LocationAvecOptionAchat : crée
```

| Participant | Classe(s) |
|---|---|
| Creator | `Conseiller` (méthode de fabrique `CreerFinancement`, algorithme `Proposer`) |
| ConcreteCreator | `ConseillerParticulier`, `ConseillerSociete`, `ConseillerLoa` |
| Product | `IFinancement` |
| ConcreteProduct | `PaiementComptant`, `CreditClassique`, `LocationAvecOptionAchat` |

2. Pour ajouter la LOA, on n'a fait qu'**ajouter** du code : la classe `LocationAvecOptionAchat` (dans `Financements.cs`) et la classe `ConseillerLoa` (dans `Conseillers.cs`). Ni `Conseiller.Proposer`, ni les autres conseillers, ni les autres financements n'ont été modifiés. C'est le principe **ouvert/fermé** (OCP) : le code est ouvert à l'extension (un nouveau couple conseiller/financement) et fermé à la modification. (Avec un fichier par classe, on n'aurait touché aucun fichier existant.)

3. La méthode de fabrique est un **détail d'implémentation** de `Proposer` : c'est un point d'extension réservé aux sous-classes, pas un service offert aux clients. Si elle était publique, le code client pourrait l'appeler directement et contourner `Proposer` ; il dépendrait alors du produit au lieu de dépendre seulement du créateur. `protected` permet aux sous-classes de la redéfinir tout en la cachant à l'extérieur (encapsulation).

## Partie B · Builder

4.

| Participant | Classe(s) |
|---|---|
| Builder | `IConfigurateur<TResultat>` |
| ConcreteBuilder | `ConfigurationBuilder`, `FicheTexteBuilder` |
| Director | `Packs` |
| Product | `Configuration` (pour `ConfigurationBuilder`) et `string`, la fiche texte (pour `FicheTexteBuilder`) |

5. **Rien.** `Packs` ne dépend que de l'interface `IConfigurateur<TResultat>` ; ses méthodes sont génériques sur `TResultat`. Le directeur connaît l'**ordre des étapes** (le « quoi »), le builder concret connaît la **représentation** (le « comment »). Un nouveau builder produit donc une nouvelle représentation sans changer le directeur (OCP).

6. C'est le **`ConfigurationBuilder`** qui le refuse, dans `Resultat()`, car l'option Attelage est réservée aux automobiles. Ce n'est pas au directeur de le faire : sa responsabilité est d'enchaîner les étapes d'un pack, pas de connaître les règles de validité d'un véhicule. La règle métier appartient à la représentation qui en a besoin : la `FicheTexteBuilder`, elle, n'a pas cette règle. Si le directeur validait, il faudrait dupliquer la règle dans chaque directeur, et un client qui utilise le builder sans directeur pourrait produire une configuration invalide. Le builder garantit qu'il ne produit jamais un produit incohérent.

## Partie C · Singleton

Version naïve : nombre d'instances créées, et explication :

Avec `public static ParametresVenteGlobaux Instance => _instance ??= new ParametresVenteGlobaux();`, le test des huit threads crée **8 instances** (au lieu d'1) : chaque essai mesuré en a créé 8.
`??=` n'est pas atomique : c'est « lire `_instance` ; s'il est null, construire puis affecter ». Les 8 threads, libérés en même temps, lisent tous `null` avant qu'aucun n'ait fini de construire, car le constructeur dure 50 ms (`Thread.Sleep`). Chacun construit donc sa propre instance (condition de course, *check-then-act*). Le dernier qui affecte gagne, et les threads n'obtiennent pas tous le même objet.
Correction : `Lazy<T>` (mode par défaut `ExecutionAndPublication`) garantit que la fabrique n'est exécutée qu'une fois, même en concurrence. La classe est `sealed` et son constructeur `private`.

7. Un builder **a un état** (modèle, couleur, liste d'options en cours). En singleton, il serait partagé par toutes les requêtes et tous les utilisateurs : les options d'un client se mélangeraient avec celles d'un autre, d'une configuration à la suivante, et avec des problèmes de concurrence entre threads. Il doit donc être `Transient` (un neuf par utilisation). Le directeur `Packs` est **sans état** : il reçoit le builder en paramètre et ne fait qu'enchaîner des appels. Une seule instance partagée est sans danger.

8. **Non.** Si `ConfigurationBuilder` lisait directement `ParametresVenteGlobaux.Instance.TauxTva`, la TVA serait figée à 20 % et cachée dans le code (dépendance implicite, couplage fort à une classe concrète globale). Le test ne pourrait pas fournir une TVA à 10 % : on ne peut ni remplacer l'instance ni en créer une autre. Avec l'injection, le builder dépend d'une abstraction (`IParametresVente`) reçue par le constructeur, et le test passe un faux `TvaReduite`.
Dans une application ASP.NET Core, je choisis la **seconde version** : une classe ordinaire enregistrée en `AddSingleton<IParametresVente, ParametresVente>()`. On garde l'unicité de l'instance (c'est le conteneur qui la garantit, de façon thread-safe), sans les défauts du Singleton classique : état global, couplage, code non testable. Le choix de la durée de vie est fait à un seul endroit (`Composition`).

## Bonus · Abstract Factory

Conception : `IMarche` est la fabrique abstraite, avec `CreerParametres()` → `IParametresVente` et `CreerFormatPrix()` → `IFormatPrix`. `MarcheFrance` crée `ParametresVenteFrance` + `FormatPrixEuro` ; `MarcheSuisse` crée `ParametresVenteSuisse` + `FormatPrixFranc`. La `Vitrine` reçoit un seul `IMarche` et obtient les deux produits de **la même famille**, sans `if`, `switch` ni `is` : impossible de mélanger la TVA d'un pays et le format de l'autre.

9. **Ajouter la Belgique** coûte 3 classes : `MarcheBelgique`, `ParametresVenteBelgique` et un format (ici on pourrait même réutiliser `FormatPrixEuro`, donc 2 classes seulement). Aucune classe existante n'est modifiée (OCP respecté).
**Ajouter un nouveau produit** (par exemple les frais de livraison) coûte beaucoup plus cher : une nouvelle interface `IFraisLivraison`, une méthode `CreerFraisLivraison()` dans `IMarche`, donc **une modification de toutes les fabriques concrètes** (France, Suisse, Belgique…), plus une implémentation du produit par marché. C'est la faiblesse connue de l'Abstract Factory : ajouter une famille est facile, ajouter un type de produit est coûteux.
