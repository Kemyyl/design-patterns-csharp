# TP 3 · Réponses

Binôme :

## Partie A · Observer

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Commande {
    -List~IObservateurCommande~ observateurs
    +Statut Statut
    +event StatutModifie
    +Abonner(IObservateurCommande)
    +Desabonner(IObservateurCommande)
    +ChangerStatut(Statut)
  }
  class IObservateurCommande {
    <<interface>>
    +StatutModifie(commande, ancien, nouveau)
  }
  class AvisClient { -IMessagerie messagerie }
  class JournalDeSuivi { +List~string~ Lignes }
  class EnqueteSatisfaction { -IMessagerie messagerie }
  class IMessagerie { <<interface>> +Envoyer(destinataire, message) }
  Commande o--> "*" IObservateurCommande : notifie
  IObservateurCommande <|.. AvisClient
  IObservateurCommande <|.. JournalDeSuivi
  IObservateurCommande <|.. EnqueteSatisfaction
  AvisClient --> IMessagerie
  EnqueteSatisfaction --> IMessagerie
```

| Participant | Classe(s) |
|---|---|
| Subject | `Commande` (avec `Abonner`, `Desabonner`, `ChangerStatut`) |
| Observer | `IObservateurCommande` |
| ConcreteObserver | `AvisClient`, `JournalDeSuivi`, `EnqueteSatisfaction` |

2. L'enquête appelle `commande.Desabonner(this)` **pendant** que la commande parcourt sa liste d'abonnés avec un `foreach`. Retirer un élément d'une `List<T>` en cours d'énumération invalide l'énumérateur : au tour suivant, `MoveNext` lève une `InvalidOperationException` (« Collection was modified »). Le journal, abonné après l'enquête, ne serait alors jamais notifié.
Pour l'éviter, `ChangerStatut` parcourt une **copie** de la liste (`_observateurs.ToArray()`). Les désabonnements modifient la vraie liste et ne touchent pas la copie en cours de parcours. Ils prennent effet à la notification suivante.

3. **Interface `IObservateurCommande`** : le contrat est explicite et nommé. Un observateur est un vrai objet, qui peut avoir un état (le journal et ses lignes), des dépendances injectées (la messagerie), et se désabonner lui-même proprement. La commande maîtrise la liste des abonnés (pas de doublon, ordre connu).
**Événement `StatutModifie`** : c'est l'idiome natif de .NET. Il n'y a besoin d'aucune classe : une simple lambda s'abonne avec `+=`, ce qui est très léger pour un besoin ponctuel (journalisation, interface graphique, test). Le compilateur gère la liste des abonnés, et seul le propriétaire peut déclencher l'événement.

## Partie B · Command

4.

| Participant | Classe(s) |
|---|---|
| Command | `ICommande` |
| ConcreteCommand | `AjouterOption`, `RetirerOption`, `ChangerCouleur`, `MacroCommande`, `Reinitialiser` |
| Invoker | `Historique` (et `MacroCommande` pour ses sous-commandes) |
| Receiver | `Configuration` |

Le client est le code qui crée les commandes : le configurateur du site, ou `Packs`.

5. Pour annuler, une commande doit pouvoir reconstruire l'état d'avant. Pour **`AjouterOption`**, l'inverse se déduit entièrement des paramètres reçus : on retire l'option qu'on a ajoutée. Il n'y a rien à mémoriser.
**`ChangerCouleur`** écrase l'ancienne couleur. Une fois exécutée, cette information est perdue dans la configuration, donc la commande doit la mémoriser dans un champ au moment d'`Executer`.
**`RetirerOption`** perd la **position** de l'option dans la liste. Pour la remettre à la même place, elle doit mémoriser l'index avant de retirer.
Une commande annulable garde donc juste assez d'état pour défaire ce que les paramètres ne suffisent pas à reconstruire.

6. `MacroCommande` combine **Command** et **Composite** : elle *est* une `ICommande` et *contient* des `ICommande`, dont elle traite l'ensemble comme une seule. L'invocateur ne fait pas la différence entre une commande simple et une macro, et une macro peut contenir d'autres macros.
L'annulation se fait en **ordre inverse** parce que chaque commande a été exécutée sur l'état laissé par la précédente. Pour retrouver l'état de départ, il faut dépiler comme une pile (LIFO). Exemple du test : rouge, puis noir. Annuler dans l'ordre direct remettrait d'abord « blanc » (couleur d'avant rouge), puis « rouge » (couleur d'avant noir) : on finirait sur rouge au lieu de blanc. Dans l'ordre inverse, noir redevient rouge, puis rouge redevient blanc, ce qui est correct. C'est la même raison qui impose de défaire, dans l'ordre inverse, les commandes déjà faites quand une macro échoue (tout ou rien).

## Partie C · Chain of Responsibility

7.
- **Ouvert/fermé et responsabilité unique** : chaque règle est une petite classe testable isolément. Ajouter, retirer ou remplacer un contrôle se fait sans toucher aux autres ni à une grosse méthode de `if`.
- **Composition dynamique** : l'ordre et la composition de la chaîne se décident à l'assemblage (`a.Puis(b).Puis(c)`), voire à l'exécution. On peut avoir des chaînes différentes selon le canal ou le client, et réutiliser les mêmes maillons, ce qui est impossible avec des `if` figés dans une méthode.

8. On crée une classe `ControleSolvabilite : Controle` qui redéfinit `MotifDeRefus`, et on la place en **tête** de la chaîne dans `ChaineDeControles.Standard` : `solvabilite.Puis(stock).Puis(acompte).Puis(remise)`, en renvoyant `solvabilite`. Aucun des contrôles existants ni `Controle` ne change : seul le point d'assemblage est modifié.

9. Les deux enchaînent des objets, mais avec des **intentions opposées** :
- `MacroCommande` exécute **toutes** ses commandes, pour produire un effet combiné (et annule tout en cas d'échec). C'est un composite : l'ensemble est traité comme un seul objet.
- La chaîne de `Controle` cherche **qui traite (ou refuse)** la demande : chaque maillon peut **arrêter** la propagation, et le premier refus termine la chaîne. On découple l'émetteur de la demande de ses traitants, sans savoir à l'avance lequel répondra.

## Bonus · Memento

10. **Mémoriser une seule valeur** (commande « inverse calculable ») convient quand l'action touche une petite partie de l'état et que l'inverse se reconstruit avec peu d'information : l'ancienne couleur, la position d'une option. C'est léger en mémoire, ce qui compte avec un long historique. En revanche, il faut écrire et maintenir un `Annuler` correct pour chaque commande.
**Mémoriser tout l'état** (Memento) convient quand l'action est destructive ou touche beaucoup de choses, et que son inverse ne se calcule pas : une réinitialisation, un import, une transformation complexe. C'est simple et sûr (on restaure exactement l'état d'avant), et l'encapsulation est préservée, puisque seule la `Configuration` lit le contenu de l'instantané. Le prix est la mémoire, avec une copie complète par sauvegarde, coûteuse si l'état est gros ou les sauvegardes nombreuses.
