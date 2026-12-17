using Foot.Domaine;

namespace Foot.Tests;

// Kahoot Q6, Q7, Q8 et Q18 : le lien Equipe "1" <--> "*" Joueur, dans les deux sens.
public class BinavigabiliteTests
{
    // Kahoot Q6 — sens Joueur → Equipe.
    // Kahoot Q18 — Assert.Same : les deux désignent le MÊME objet (Assert.Equal compare des valeurs).
    [Fact]
    public void Un_joueur_connait_son_equipe()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        var lafont = new Joueur("Lafont", 1, nantes);

        Assert.Same(nantes, lafont.Equipe); // Q18 — Assert.Same : les deux désignent le MÊME objet (Assert.Equal compare des valeurs).
    }

    // Kahoot Q6 — sens Equipe → Joueur : le lien retour existe aussi.
    [Fact]
    public void L_equipe_connait_le_joueur_cree_chez_elle()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        var lafont = new Joueur("Lafont", 1, nantes);

        Assert.Contains(lafont, nantes.Joueurs);
    }

    // Kahoot Q7 — AjouterJoueur est internal : ce projet de tests ne peut pas l'appeler.
    // Le seul moyen d'entrer dans une équipe est le constructeur de Joueur.
    [Fact]
    public void Le_seul_moyen_d_entrer_dans_l_equipe_est_le_constructeur_de_Joueur()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");
        var lafont = new Joueur("Lafont", 1, nantes);

        // nantes.AjouterJoueur(lafont);   // Décommentez : erreur CS0122 (inaccessible, internal).

        Assert.Single(nantes.Joueurs);
    }

    // Kahoot Q8 — Joueurs est un IReadOnlyList : on le parcourt, on n'y ajoute rien.
    [Fact]
    public void La_liste_des_joueurs_se_parcourt_mais_ne_se_modifie_pas()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");
        var lafont = new Joueur("Lafont", 1, nantes);
        new Joueur("Mohamed", 10, nantes);

        // nantes.Joueurs.Add(lafont);   // Décommentez : erreur CS1061 (IReadOnlyList n'a pas de Add).

        int total = 0;
        foreach (Joueur joueur in nantes.Joueurs)
        {
            total = total + joueur.Numero;
        }
        Assert.Equal(11, total);   // 1 + 10
    }
}
