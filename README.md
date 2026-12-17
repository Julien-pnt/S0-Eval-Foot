# Foot — redémarrage S1 : les bases de l'objet (version PROF, commentée)

_Document formateur. La version étudiant (`CodeEtudiant/Foot`) contient le même code **sans aucun commentaire**. Ici, chaque réponse du Kahoot est marquée `// Kahoot Qn` à l'endroit où l'étudiant doit la trouver : c'est le **corrigé des annotations**._

## Déroulé en séance

| Temps | Étudiants | Prof |
|---|---|---|
| 1. Analyser (10 min) | lisent `Equipe.cs`, `Joueur.cs`, les tests | circule, ne répond pas sur le fond |
| 2. Vérifier (5 min) | `dotnet test Foot.slnx` → 16 verts ; `dotnet run --project src/Foot.App` | aide sur l'environnement uniquement |
| 3. Kahoot (25 min) | 20 questions, 60 s, projet ouvert | lit les scores, note les questions ratées |
| 4. Annoter et rendre (10 min) | écrivent `// Qn` sur la ligne où ils ont trouvé chaque réponse, **un commit par question** (`git commit -am "Q4 : …"`), puis `git push` | compare avec les marques `// Kahoot Qn` de cette version (`git log --oneline`, `git diff` depuis le premier commit) |


C'est le cas de la séance 0 : une **équipe** et ses **joueurs**, liés dans les deux sens.

```text
Equipe "1" <--> "*" Joueur
```

Pendant le Kahoot, les étudiants ont le droit d'ouvrir le projet ; chaque question nomme un fichier.

## Lancer les tests

Depuis le dossier `Foot` :

```bash
dotnet test Foot.slnx
```

Attendu : **16 tests verts**.

## Le contenu

```mermaid
classDiagram
    direction LR
    class Equipe {
        -string _nom
        -string _devise
        -List~Joueur~ _joueurs
        +Equipe()
        +Equipe(nom, devise)
        +string Nom
        +string Devise
        +IReadOnlyList~Joueur~ Joueurs
        ~AjouterJoueur(joueur)
    }
    class Joueur {
        -string _nom
        -int _numero
        -Equipe _equipe
        +Joueur(nom, numero, equipe)
        +string Nom
        +int Numero
        +Equipe Equipe
    }
    Equipe "1" <--> "*" Joueur
```

Dans le diagramme, `~` signifie `internal` : visible seulement dans le projet `Foot.Domaine`.

| Dossier | Rôle |
|---|---|
| `src/Foot.Domaine` | le métier : `Equipe.cs`, `Joueur.cs` |
| `src/Foot.App` | un programme console à suivre au débogueur (`Program.cs`) |
| `tests/Foot.Tests` | les tests, un fichier par thème |

## Où trouver les réponses du Kahoot

| Questions | Fichier de tests | Fichier du domaine |
|---|---|---|
| Q1, Q2, Q11, Q15, Q20 : objet, lecture seule, `private`, `ToString`, Arrange/Act/Assert | `ObjetTests.cs` | `Equipe.cs`, `Program.cs` |
| Q3, Q4 : constructeurs, `: this()` | `ConstructeurTests.cs` | `Equipe.cs` |
| Q5 : références | `ReferenceTests.cs` | `Program.cs` |
| Q6, Q7, Q8, Q18 : lien dans les deux sens, `internal`, `IReadOnlyList`, `Assert.Same` | `BinavigabiliteTests.cs` | `Equipe.cs`, `Joueur.cs` |
| Q9, Q10, Q16, Q17 : règles métier, ordre des instructions, exceptions, `[Theory]` | `RegleTests.cs` | `Joueur.cs` |
| Q12, Q13, Q14 : `readonly`, `const`, `this` | — | `Joueur.cs` |
| Q19 : multiplicités | ce README (diagramme) | `Joueur.cs` |

## Pour aller plus loin (après le Kahoot)

Certaines lignes de tests sont en commentaire. **Décommentez-en une, lancez `dotnet build`, lisez l'erreur, puis remettez le commentaire :**

| Fichier | Ligne | Erreur attendue |
|---|---|---|
| `ObjetTests.cs` | `nantes.Nom = "PSG";` | CS0200 : la propriété est en lecture seule |
| `ObjetTests.cs` | `nantes._joueurs.Clear();` | CS0122 : inaccessible (`private`) |
| `BinavigabiliteTests.cs` | `nantes.AjouterJoueur(lafont);` | CS0122 : inaccessible (`internal`) |
| `BinavigabiliteTests.cs` | `nantes.Joueurs.Add(lafont);` | CS1061 : `IReadOnlyList` n'a pas de `Add` |

Deux expériences dans le domaine (annulez-les ensuite avec `git restore` ou Ctrl+Z) :

1. Dans `Equipe.cs`, supprimez `: this()` : quel test devient rouge ? Pourquoi ?
2. Dans `Joueur.cs`, déplacez le `if` qui vérifie le numéro **à la fin** du constructeur : quel test devient rouge ? Suivez-le au débogueur (F11).
