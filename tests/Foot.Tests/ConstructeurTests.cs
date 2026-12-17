using Foot.Domaine;

namespace Foot.Tests;

// Kahoot Q3 et Q4 : le constructeur par défaut et l'enchaînement « : this() ».
public class ConstructeurTests
{
    // Kahoot Q3 — le constructeur par défaut donne un nom à l'équipe.
    [Fact]
    public void Le_constructeur_par_defaut_donne_le_nom_Sans_nom()
    {
        var equipe = new Equipe();

        Assert.Equal("Sans nom", equipe.Nom);
    }

    [Fact]
    public void Le_constructeur_par_defaut_cree_une_equipe_utilisable()
    {
        var equipe = new Equipe();

        new Joueur("Remplaçant", 12, equipe);

        Assert.Single(equipe.Joueurs);
    }

    // Kahoot Q4 — Equipe(nom, devise) appelle d'abord Equipe() grâce à « : this() » :
    // c'est Equipe() qui crée la liste. Supprimez « : this() » dans Equipe.cs : ce test devient rouge.
    [Fact]
    public void Le_constructeur_avec_un_nom_a_aussi_une_liste_de_joueurs()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        Assert.Empty(nantes.Joueurs);
    }
}
