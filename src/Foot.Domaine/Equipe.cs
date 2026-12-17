namespace Foot.Domaine;

// Une équipe et ses joueurs : relation 1 → *, navigable dans les deux sens (binavigable).
// Kahoot Q1
public class Equipe 
{
    // Champs privés : l'état de l'objet. Personne, hors de la classe, ne peut les modifier directement.
    // Kahoot Q11 — private : seul le code de la classe Equipe peut utiliser _joueurs.
    private readonly string _nom;
    private readonly string _devise;
    private readonly List<Joueur> _joueurs; // Q11 — private : seul le code de la classe Equipe peut utiliser _joueurs.

    // Constructeur par défaut : c'est lui qui crée la liste (sans lui, _joueurs vaudrait null).
    // Kahoot Q3 — new Equipe().Nom vaut "Sans nom"
    public Equipe()
    {
        _nom = "Sans nom"; // Q3
        _devise = "";
        _joueurs = [];
    }

    // « : this() » appelle d'abord le constructeur par défaut : la liste existe déjà ici.
    // Kahoot Q4 — : this() appelle d'abord le constructeur par défaut.
    public Equipe(string nom, string devise) : this()
    {
        _nom = nom; // Il appel le constructeur par défaut avant d'exécuter le corps de ce constructeur.
        _devise = devise;
    }

    // Propriétés en lecture seule (un get, pas de set) : on observe l'objet sans pouvoir le casser.
    // Kahoot Q2 
    public string Nom { get { return _nom; } }
    public string Devise { get { return _devise; } }

    // On donne la liste sous la forme IReadOnlyList : on peut la lire et la parcourir, pas y ajouter.
    // Kahoot Q8 — nantes.Joueurs.Add(…) ne compile pas (CS1061) : IReadOnlyList n'a pas de Add.
    // C'est une liste on ne peut pas ajouter de joueur directement à l'équipe, il faut passer par le constructeur de Joueur.
    public IReadOnlyList<Joueur> Joueurs { get { return _joueurs; } }

    // Règle métier : deux joueurs d'une même équipe n'ont pas le même numéro.
    // internal : seul le projet Foot.Domaine peut l'appeler.
    // La seule porte d'entrée dans l'équipe est donc le constructeur de Joueur.
    // Kahoot Q7 — internal : Foot.Tests ne peut pas appeler AjouterJoueur (CS0122).
    internal void AjouterJoueur(Joueur joueur) // C'est Foot.Domaine qui appelle cette méthode, car elle est interne au domaine Foot 
    {
        foreach (Joueur deja in _joueurs)
        {
            if (deja.Numero == joueur.Numero)
            {
                // Kahoot Q9 — numéro déjà pris : InvalidOperationException.
                throw new InvalidOperationException($"Le numéro {joueur.Numero} est déjà pris dans {_nom}."); // Il met une erreur pour dire que c'est déjà pris, il ne peut pas ajouter le joueur à l'équipe
            }
        }

        _joueurs.Add(joueur);
    }

    // Kahoot Q15 — override : Equipe redéfinit ToString ; Console.WriteLine(nantes) l'utilise.
    public override string ToString() // Q15 — override : Equipe redéfinit ToString ; Console.WriteLine(nantes) l'utilise.
    {
        return $"{_nom} « {_devise} » ({_joueurs.Count} joueurs)";
    }
}
