using Foot.Domaine;

namespace Foot.Tests;

// Kahoot Q9, Q10, Q16 et Q17 : les règles métier et l'ordre des instructions dans le constructeur.
public class RegleTests
{
    // Kahoot Q9 — deux joueurs d'une même équipe n'ont pas le même numéro.
    [Fact]
    public void Un_numero_deja_pris_est_refuse()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");
        new Joueur("Mohamed", 10, nantes);

        Assert.Throws<InvalidOperationException>(() => new Joueur("Imposteur", 10, nantes));
    }

    // Kahoot Q16 — un numéro hors de 1 à 99 : ArgumentOutOfRangeException.
    // Kahoot Q17 — une [Theory] avec deux [InlineData] : xUnit lance DEUX tests.
    [Theory] // Q17 - Theory
    [InlineData(0)] // Q17 - Paramètre de test : 0 est hors de 1 à 99
    [InlineData(100)] // Q17 - Paramètre de test : 100 est hors de 1 à 99
    public void Un_numero_hors_de_1_a_99_est_refuse(int numero)
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        Assert.Throws<ArgumentOutOfRangeException>(() => new Joueur("Hors cadre", numero, nantes));
    }

    // Kahoot Q10 — on valide AVANT de créer le lien : un joueur refusé n'entre pas dans l'équipe.
    // Dans Joueur.cs, déplacez le if à la fin du constructeur : ce test devient rouge.
    [Fact]
    public void Un_joueur_refuse_n_entre_pas_dans_l_equipe()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");

        try
        {
            new Joueur("Hors cadre", 100, nantes);
        }
        catch (ArgumentOutOfRangeException)
        {
            // refus attendu
        }

        Assert.Empty(nantes.Joueurs);
    }
}
