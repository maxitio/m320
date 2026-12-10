namespace Bibliothekssystem;

// Aufgabe 4: Neue Anforderung DVD (Buch und Zeitschrift bleiben unverändert!)
public class DVD : Medium
{
    private readonly int _laufzeitInMinuten;
    private readonly string _regisseur;

    public DVD(string titel, int erscheinungsjahr, string inventarnummer, int laufzeitInMinuten, string regisseur)
        : base(titel, erscheinungsjahr, inventarnummer)
    {
        _laufzeitInMinuten = laufzeitInMinuten;
        _regisseur = regisseur;
    }

    public int GetLaufzeitInMinuten() => _laufzeitInMinuten;
    public string GetRegisseur() => _regisseur;

    public override string Beschreibung()
    {
        return $"DVD: {base.Beschreibung()} | Regie: {_regisseur}, {_laufzeitInMinuten} Min.";
    }
}
