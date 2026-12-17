using Foot.Domaine;

namespace Foot.Tests;

// Kahoot Q5 : une variable de type classe contient une RÉFÉRENCE vers l'objet.
public class ReferenceTests
{
    // Kahoot Q5 — deux variables, un seul objet.
    [Fact]
    public void Deux_variables_peuvent_designer_la_meme_equipe()
    {
        var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise");
        Equipe memeEquipe = nantes;

        new Joueur("Pallois", 4, memeEquipe);

        Assert.Same(nantes, memeEquipe);
        Assert.Single(nantes.Joueurs);   // le joueur entré par memeEquipe est bien dans nantes
    }
}
