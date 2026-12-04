# Lab 3 — C# Console Application

Projet : **Lab3Library**. Sujet : gestion simplifiée de livres dans une bibliothèque.
Exemple préparé à partir des consignes fournies. Lis le code et personnalise-le pour pouvoir expliquer ton travail individuel.

## Ouvrir et exécuter

1. Extraire le ZIP, puis ouvrir le dossier `Lab3Library` dans VS Code ou le fichier `Lab3Library.csproj` dans Visual Studio.
2. Installer le SDK .NET 8 si nécessaire. Un runtime seul ne suffit pas à compiler ce projet.
3. Dans un terminal placé dans le dossier contenant `Lab3Library.csproj`, lancer :

```sh
dotnet run
```

Le fichier `.csproj` fourni cible .NET 8. Si ton enseignant impose une autre version, utilise celle du cours lors de la création du projet et copie les deux fichiers `.cs` dedans.

Pour recréer un projet avec un point d'entrée explicite, depuis le dossier parent :

```sh
dotnet new console --name Lab3Library --use-program-main
```

Remplacer ensuite `Program.cs` et ajouter `Book.cs`. Les deux fichiers utilisent `namespace Lab3Library`, identique au nom du dossier et du projet.

## Éléments demandés

| Consigne | Réalisation |
| --- | --- |
| Application console C# | `Lab3Library.csproj` et `Program.cs` |
| Modèle classique | `using System`, namespace, classe `Program`, méthode `static void Main(string[] args)` |
| Nouvelle classe | `Book` dans `Book.cs` |
| Propriétés | `Title`, `Author`, `PageCount`, `DailyLateFee`, `IsAvailable` |
| Plusieurs méthodes | `DisplayInfo`, `BorrowBook`, `ReturnBook`, `CalculateLateFee` |
| Types de données | `string`, `int`, `decimal`, `bool` |
| Convention de nommage | PascalCase pour projet, namespace, classes, propriétés et méthodes ; camelCase pour paramètres et variables locales |
| Démonstration | Deux objets, emprunt, refus d'un second emprunt, pénalité, retour et entrée invalide |

## Comprendre les types et les méthodes

- `string` : texte, pour le titre et l'auteur.
- `int` : entier, pour les pages et les jours de retard.
- `decimal` : nombre décimal utilisé ici pour les montants ; `0.50m` est un littéral de type decimal.
- `bool` : valeur `true` ou `false`, pour la disponibilité et le résultat des opérations.
- `void` : la méthode ne renvoie aucune valeur. `DisplayInfo()` affiche des informations.
- `BorrowBook()` et `ReturnBook()` renvoient un booléen indiquant si l'opération a réussi.
- `CalculateLateFee(int daysLate)` reçoit un entier et renvoie un decimal. Pour trois jours : `3 × 0.50 = 1.50`.

## Présentation courte en anglais

“My project is a console application called Lab3Library. It represents books in a small library. The Book class has five properties with string, int, decimal and bool data types. Its constructor initializes each book. The methods display information, borrow a book, return it and calculate a late fee. In Main, I create two separate objects. I demonstrate a successful loan, a rejected second loan, a late fee calculation and the return of the book. I also handle a negative number of days. The namespace matches the project name.”

## Questions pour l'oral

**Quelle différence entre une classe et un objet ?** Une classe définit les propriétés et les comportements. `firstBook` et `secondBook` désignent deux instances distinctes de `Book`.

**À quoi sert le constructeur ?** Il est exécuté lors de `new Book(...)` pour vérifier et initialiser les données. Il porte le nom de la classe et n'a pas de type de retour.

**Pourquoi `private set` ?** Les propriétés sont lisibles depuis `Program`, mais leur modification est réservée à la classe `Book`. La disponibilité change via les méthodes d'emprunt et de retour.

**Pourquoi Main est-elle static ?** Le programme peut démarrer sans créer une instance de `Program`. Les méthodes de `Book` utilisent les données de chaque instance.

**Paramètre et argument ?** `daysLate` est le paramètre de `CalculateLateFee`. Dans `CalculateLateFee(3)`, `3` est l'argument.

**Que signifie return ?** Il termine l'exécution de la méthode et fournit, quand la méthode en prévoit une, une valeur au code appelant.

**Pourquoi le second emprunt échoue-t-il ?** Le premier a mis `IsAvailable` à `false`. Le second retourne donc `false` sans modifier l'objet.

**Pourquoi try/catch ?** La méthode refuse un nombre de jours négatif en lançant une exception. Main intercepte cette exception et affiche un message.

## Sources et limites

- Consignes Lab 3 copiées dans la demande, indiquées comme modifiées le 30 novembre 2026.
- Microsoft Learn, “C# console app template generates top-level statements”, mise à jour affichée le 3 mars 2026, consulté le 4 décembre 2026 : https://learn.microsoft.com/en-us/dotnet/core/tutorials/top-level-templates
- Les dépôts GitHub indiqués dans la consigne n'étaient pas accessibles via l'outil de consultation pendant la préparation ; leur contenu n'a pas pu être comparé à cet exemple.
- Les titres, auteurs, nombres de pages et tarifs sont des données fictives de démonstration.
- Le SDK .NET n'est pas installé dans l'environnement de préparation. La compilation et l'exécution ont été vérifiées avec le compilateur C# du .NET Framework installé ; `dotnet build` sur le projet .NET 8 n'a pas pu être exécuté ici.
