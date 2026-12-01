# TP 2 · Réponses

Binôme :

## Partie A · Adapter

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Caisse { +Encaisser(moyen, montantEuros) string }
  class IServicePaiement {
    <<interface>>
    +Payer(moyen, montantEuros) ResultatPaiement
  }
  class AdaptateurPayFlux { -PayFluxClient payFlux +Payer(moyen, montantEuros) ResultatPaiement }
  class AdaptateurStripo { -StripoGateway stripo +Payer(moyen, montantEuros) ResultatPaiement }
  class PayFluxClient { +Debit(cardToken, amountCents, currency) int }
  class StripoGateway { +CreateCharge(ChargeRequest) ChargeResponse }
  Caisse --> IServicePaiement
  IServicePaiement <|.. AdaptateurPayFlux
  IServicePaiement <|.. AdaptateurStripo
  AdaptateurPayFlux --> PayFluxClient : délègue
  AdaptateurStripo --> StripoGateway : délègue
```

| Participant | Classe(s) |
|---|---|
| Target | `IServicePaiement` |
| Client | `Caisse` |
| Adaptee | `PayFluxClient`, `StripoGateway` |
| Adapter | `AdaptateurPayFlux`, `AdaptateurStripo` (adaptateurs d'objet, par composition) |

Différences relevées :
- **PayFlux** : nom `Debit` au lieu de `Payer`, montant en centimes (`long`) au lieu d'euros (`decimal`), devise obligatoire, réponse sous forme de code `int` (0, 5, 51…), panne signalée par une `PayFluxException`.
- **Stripo** : nom `CreateCharge`, paramètre objet `ChargeRequest` (avec une description), montant en `double`, réponse `ChargeResponse` avec un statut texte (`"succeeded"`/`"failed"`) et un `FailureCode`.

2. La `Caisse` ne doit connaître **aucun prestataire** : elle dépend uniquement de `IServicePaiement`. Si la `PayFluxException` remontait, la Caisse devrait référencer le SDK PayFlux pour l'attraper : l'abstraction « fuirait », et changer de prestataire obligerait à modifier la Caisse. Le contrat de la cible exprime la panne par une valeur, `StatutPaiement.Indisponible`. Traduire les erreurs fait partie de l'adaptation, au même titre que les noms et les unités. C'est aussi plus robuste : une panne de paiement est un cas métier prévu, pas un crash de l'application.

3. `double` est un type binaire à virgule flottante : la plupart des montants décimaux (0,10 ; 29 880,07…) n'y sont **pas représentables exactement**. Les calculs et les comparaisons accumulent des erreurs d'arrondi (par exemple `0.1 + 0.2 != 0.3`), et l'on peut se retrouver à un centime près, ce qui est inacceptable sur de l'argent. Tout le code AutoNova reste donc en `decimal`. La conversion vers `double` est faite **dans l'adaptateur, à la frontière, au dernier moment**, après un arrondi au centime, et uniquement parce que l'API externe l'impose. De même, la conversion en centimes pour PayFlux est faite en `decimal` (`montant * 100`) avant le passage en `long`.

## Partie B · Decorator

4. Par héritage, il faudrait une classe par combinaison d'options pour chaque modèle. Avec 4 options, il y a 2⁴ = 16 sous-ensembles d'options, donc 16 × 3 = **48 classes** (45 si l'on ne compte pas les 3 modèles nus). Et encore, sans compter l'ordre, qui change le prix avec la garantie, ni la possibilité de prendre une option deux fois. Avec le Decorator, j'ai écrit **5 classes** : le décorateur abstrait `Option` et les 4 options concrètes. Elles se combinent librement à l'exécution, sur n'importe quel modèle.

5. `ExtensionGarantie` calcule 5 % du prix **de ce qu'elle enveloppe**. Appliquée en dernier (`Garantie(Gps(Aster))`), elle couvre aussi le GPS : (24 900 + 450) × 1,05 = 26 617,50 €. Appliquée en premier (`Gps(Garantie(Aster))`), elle ne couvre que le modèle : 24 900 × 1,05 + 450 = 26 595 €. Chaque décorateur ne voit que l'objet qu'il enveloppe, donc l'ordre d'empilement compte.
Le service commercial doit choisir **la garantie en dernier**, puisqu'elle couvre tout le véhicule, options comprises. Pour l'imposer, on ne laisse pas l'ordre au hasard des cases cochées : par exemple, dans `Configurateur.Appliquer`, on trie les codes pour placer `GAR5` à la fin, ou on traite la garantie à part (appliquée systématiquement après les autres options). On peut aussi passer par une fabrique ou un builder de véhicule qui applique toujours la garantie en dernier.

6. On **ajoute** une classe `Jantes19(IVehicule v) : Option(v)` (description `+ jantes 19 pouces`, prix `+ 1200 €`), par exemple dans `Options.cs`, et on ajoute **une entrée** `["J19"] = v => new Jantes19(v)` dans le dictionnaire de `Configurateur.cs`. Aucune autre option, ni `Modele`, ni les lots ne sont modifiés.

## Partie C · Composite

7. La récursivité est dans le **composite `Lot`** : `PrixHt` et `NombreVehicules` font la somme de `e.PrixHt` / `e.NombreVehicules` sur leurs éléments. Si un élément est lui-même un `Lot`, il refait la même somme sur ses propres éléments. `Lignes(niveau)` appelle `e.Lignes(niveau + 1)` sur chaque élément, et `Contient` parcourt l'arbre de la même façon. La récursion s'arrête sur les **feuilles** (`VehiculeVendu`), qui répondent directement. Il n'y a jamais de test de type : c'est le polymorphisme qui choisit le bon comportement.
Sans la règle C.4, un lot pourrait se contenir (directement ou via un sous-lot). L'arbre deviendrait un **graphe avec un cycle** : l'appel à `PrixHt`, `NombreVehicules` ou `Lignes` tournerait sans fin, jusqu'à une `StackOverflowException` qui fait planter tout le processus (elle ne peut pas être attrapée en .NET).

8. Avantage : **sécurité**. Une feuille (`VehiculeVendu`) n'a pas de méthode `Ajouter` qui n'aurait aucun sens et devrait lever une exception (respect de l'ISP et de Liskov). Le compilateur empêche d'ajouter quelque chose à un véhicule.
Prix : **moins de transparence**. Le code client qui manipule un `IElementVendable` ne peut pas ajouter d'élément sans connaître le type concret `Lot`. Pour construire ou modifier l'arbre, il doit garder des références typées `Lot` (ou faire un cast / un test de type). C'est le compromis classique du Composite : transparence (opérations de gestion dans le composant) ou sécurité (dans le composite seulement).

9. Le **Composite utilise le Decorator** : la feuille `VehiculeVendu` enveloppe un `IVehicule` qui peut être décoré d'options (`new Gps(Modeles.Volt())`). Son `Nom` et son `PrixHt` viennent de la chaîne de décorateurs. On peut d'ailleurs voir `VehiculeVendu` lui-même comme un petit **adaptateur** de `IVehicule` vers `IElementVendable` (`Description` devient `Nom`, et un véhicule compte pour 1).

## Bonus · Proxy

10. Le proxy ne lit jamais l'heure système : il reçoit un **`TimeProvider`** par son constructeur et appelle `horloge.GetUtcNow()`. Le test lui injecte une `HorlogeManuelle`, une sous-classe de `TimeProvider` dont l'heure est figée et qu'on avance à la main (`Avancer(59 min)`, puis `Avancer(1 min)`). Le temps est donc **simulé** : le test est instantané et déterministe.
Si le proxy appelait `DateTime.Now`, la dépendance au temps serait cachée et non remplaçable. Pour tester l'expiration, il aurait fallu **attendre réellement une heure** (test inutilisable), ou rendre la durée de validité configurable et attendre quelques secondes avec un `Thread.Sleep` (test lent et instable), ou encore modifier l'horloge de la machine. Il aurait fallu, de toute façon, refactorer pour injecter une abstraction de l'horloge : c'est exactement ce que fait `TimeProvider`.
