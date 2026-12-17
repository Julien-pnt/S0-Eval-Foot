namespace Foot.Domaine;

public class Joueur
{
    // const : une valeur connue à la compilation, partagée par tous les joueurs.
    // Kahoot Q13 — const : une valeur fixée à la compilation.
    private const int NumeroMin = 1;
    private const int NumeroMax = 99; // Q13 - Valeur maximum du numéro d'un joueur

    // readonly : la valeur est donnée une seule fois, dans le constructeur (un joueur ne change pas d'équipe).
    // Kahoot Q12 — _equipe est readonly : sa valeur est donnée seulement dans le constructeur.
    // Kahoot Q19 — un seul champ Equipe (et pas une liste) : un joueur appartient à exactement une équipe.
    private readonly string _nom;
    private readonly int _numero;
    private readonly Equipe _equipe; // Q12 en readonly : sa valeur est donnée seulement dans le constructeur (un joueur ne change pas d'équipe).

    // Le lien se crée dans les DEUX sens, ici et seulement ici.
    // Kahoot Q6 — après new Joueur(…, nantes) : le joueur connaît nantes ET nantes connaît le joueur. Donc ils sont liés dans les deux sens.
    public Joueur(string nom, int numero, Equipe equipe)
    {
        // Valider AVANT de créer le lien : sinon l'équipe garderait un joueur refusé.
        // Kahoot Q10 — le if est en tête pour ne jamais lier un joueur refusé.
        // Kahoot Q16 — numéro hors de 1 à 99 : ArgumentOutOfRangeException.
        if (numero < NumeroMin || numero > NumeroMax) // Q10, pour check si on a pas un numéro hors de 1 à 99
        {
            throw new ArgumentOutOfRangeException(nameof(numero), numero, // Q16 — numéro hors de 1 à 99 : ArgumentOutOfRangeException.
                $"Le numéro d'un joueur est compris entre {NumeroMin} et {NumeroMax}.");
        }
        {
            throw new ArgumentOutOfRangeException(nameof(numero), numero,
                $"Le numéro d'un joueur est compris entre {NumeroMin} et {NumeroMax}.");
        }

        _nom = nom;
        _numero = numero;
        _equipe = equipe;              // Joueur → Equipe
        equipe.AjouterJoueur(this);    // Equipe → Joueur (avec la règle du numéro unique)
                                       // Kahoot Q14 — this = le joueur en cours de création
                                       // Q14 - Le joueur est en cours de création avec this 
    }

    public string Nom { get { return _nom; } }
    public int Numero { get { return _numero; } }
    public Equipe Equipe { get { return _equipe; } }

    public override string ToString()
    {
        return $"{_numero,2} · {_nom}";
    }
}
