namespace Heizungssystem;

public class ZentraleSteuerung
{
    private readonly string _hausName;
    private readonly List<Raum> _raeume; // Komplexer Datentyp

    public ZentraleSteuerung(string hausName)
    {
        _hausName = hausName;
        _raeume = new List<Raum>();
    }

    public void RaumHinzufuegen(Raum raum)
    {
        _raeume.Add(raum);
    }

    public Raum? FindeRaum(string name)
    {
        return _raeume.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public void AlleRaeumeAnzeigen()
    {
        Console.WriteLine($"\n=== Heizungszentrale: {_hausName} ===");
        foreach (Raum r in _raeume)
        {
            Console.WriteLine("  " + r.StatusText());
        }
        Console.WriteLine();
    }

    // Zentrale steuert alle Raum-Objekte (und diese wiederum ihre Heizung-Objekte)
    public void SparmodusAktivieren(double sparTemperatur = 17.0)
    {
        Console.WriteLine($"Aktiviere Sparmodus ({sparTemperatur:F1}°C) für alle aktiven Räume...");
        foreach (Raum r in _raeume)
        {
            if (r.IstHeizungAktiv())
            {
                r.ReguliereTemperatur(sparTemperatur);
            }
        }
    }
}
