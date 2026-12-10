namespace Bibliothekssystem;

// Superklasse Medium (Aufgabe 2 & 3)
public class Medium
{
    private readonly string _titel;
    private readonly int _erscheinungsjahr;
    private readonly string _inventarnummer;
    private bool _ausgeliehen;

    public Medium(string titel, int erscheinungsjahr, string inventarnummer)
    {
        _titel = titel;
        _erscheinungsjahr = erscheinungsjahr;
        _inventarnummer = inventarnummer;
        _ausgeliehen = false;
    }

    // Gemeinsame Funktionalität (Aufgabe 3)
    public string GetTitel() => _titel;
    public int GetErscheinungsjahr() => _erscheinungsjahr;
    public string GetInventarnummer() => _inventarnummer;
    public bool IsAusgeliehen() => _ausgeliehen;

    public virtual void Ausleihen()
    {
        if (_ausgeliehen)
        {
            Console.WriteLine($"'{_titel}' ({_inventarnummer}) ist bereits ausgeliehen.");
            return;
        }
        _ausgeliehen = true;
    }

    public virtual void Zurueckgeben()
    {
        if (!_ausgeliehen)
        {
            Console.WriteLine($"'{_titel}' ({_inventarnummer}) war gar nicht ausgeliehen.");
            return;
        }
        _ausgeliehen = false;
    }

    public virtual string Beschreibung()
    {
        string status = _ausgeliehen ? "ausgeliehen" : "verfügbar";
        return $"[{_inventarnummer}] {_titel} ({_erscheinungsjahr}) - {status}";
    }
}
