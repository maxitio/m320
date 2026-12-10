namespace Bibliothekssystem;

// Subklasse Zeitschrift erbt von Medium
public class Zeitschrift : Medium
{
    private readonly int _ausgabe;
    private readonly string _monat;

    public Zeitschrift(string titel, int erscheinungsjahr, string inventarnummer, int ausgabe, string monat)
        : base(titel, erscheinungsjahr, inventarnummer)
    {
        _ausgabe = ausgabe;
        _monat = monat;
    }

    public int GetAusgabe() => _ausgabe;
    public string GetMonat() => _monat;

    public override string Beschreibung()
    {
        return $"Zeitschrift: {base.Beschreibung()} | Ausgabe {_ausgabe} ({_monat})";
    }
}
