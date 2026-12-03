# Design Patterns en C# · ESI4D (ISITECH)

Travaux pratiques du cours *Design Patterns en C#*, sur le fil rouge **AutoNova**.

| TP | Dossier | Patterns | Tests |
|---|---|---|---|
| TP 1 · Création | [`tp1-creation/`](tp1-creation) | Factory Method, Builder, Singleton puis injection de dépendances, Abstract Factory (bonus) | 31 / 31 |
| TP 2 · Structure | [`tp2-structure/`](tp2-structure) | Adapter, Decorator, Composite, Proxy (bonus) | 28 / 28 |
| TP 3 · Comportement | [`tp3-comportement/`](tp3-comportement) | Observer, Command, Chain of Responsibility, Memento (bonus) | 38 / 38 |
| Examen | [`Exam/`](Exam) | Factory Method, Builder, Adapter, Decorator, Observer | 23 / 23 |

Les réponses aux questions sont dans les `REPONSES.md` de chaque TP et de l'Exam.

## Lancer les tests

Prérequis : SDK .NET 10.

```powershell
cd tp1-creation; dotnet test
cd tp2-structure; dotnet test
cd tp3-comportement; dotnet test
cd Exam; dotnet test
```
