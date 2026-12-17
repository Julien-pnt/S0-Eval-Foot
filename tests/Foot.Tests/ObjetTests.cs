using Foot.Domaine;

namespace Foot.Tests;

// Kahoot Q1, Q2, Q11, Q15 : classe, objet, propriété en lecture seule, champ privé, ToString.
// Kahoot Q20 — chaque test : Arrange (préparer) / Act (UNE action) / Assert (vérifier).
public class ObjetTests // Q20 — chaque test : Arrange (préparer) / Act (UNE action) / Assert (vérifier).
{
    // Kahoot Q1 — Equipe est une classe ; chaque new crée un objet (une instance) différent.
    [Fact]
    public void Deux_new_creent_deux_objets_differents()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        var autreNantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        Assert.NotSame(nantes, autreNantes);   // même contenu, mais deux objets
    }

    // Kahoot Q2 — Nom n'a qu'un get : on le lit, on ne le modifie pas.
    [Fact]
    public void Le_nom_se_lit_mais_ne_se_modifie_pas()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        // nantes.Nom = "PSG";   // Décommentez cette ligne : erreur CS0200 (propriété en lecture seule).

        Assert.Equal("FC Nantes", nantes.Nom);
    }

    // Kahoot Q11 — _joueurs est private : seul le code de la classe Equipe peut l'utiliser.
    [Fact]
    public void Les_champs_prives_sont_invisibles_hors_de_la_classe()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        // nantes._joueurs.Clear();   // Décommentez cette ligne : erreur CS0122 (inaccessible, private).

        Assert.Empty(nantes.Joueurs);   // on passe par la propriété publique
    }

    // Kahoot Q15 — Equipe redéfinit ToString (override) : Console.WriteLine(nantes) l'utilise.
    [Fact]
    public void ToString_decrit_l_equipe()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        string texte = nantes.ToString();

        Assert.Equal("FC Nantes « Le jeu à la nantaise » (0 joueurs)", texte);
    }
}
