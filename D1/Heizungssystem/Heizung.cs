namespace Heizungssystem;

public class Heizung
{
    // Private Attribute -> Datenkapselung (von aussen nicht direkt veränderbar)
    private double _aktuelleTemperatur;
    private readonly double _minTemperatur;
    private readonly double _maxTemperatur;
    private bool _istEingeschaltet;

    public Heizung(double startTemperatur, double minTemperatur = 15.0, double maxTemperatur = 28.0)
    {
        _minTemperatur = minTemperatur;
        _maxTemperatur = maxTemperatur;
        _istEingeschaltet = true;
        _aktuelleTemperatur = Math.Clamp(startTemperatur, _minTemperatur, _maxTemperatur);
    }

    // Nur Lesezugriff nach aussen
    public double AktuelleTemperatur => _aktuelleTemperatur;
    public double MinTemperatur => _minTemperatur;
    public double MaxTemperatur => _maxTemperatur;
    public bool IstEingeschaltet => _istEingeschaltet;

    // Zustandsänderung über Methode mit Limit-Prüfung
    public bool SetzeTemperatur(double zielTemperatur)
    {
        if (!_istEingeschaltet)
        {
            Console.WriteLine("Hinweis: Heizung ist ausgeschaltet. Bitte zuerst einschalten.");
            return false;
        }

        if (zielTemperatur < _minTemperatur || zielTemperatur > _maxTemperatur)
        {
            Console.WriteLine($"Fehler: Temperatur {zielTemperatur:F1}°C liegt ausserhalb der Limiten ({_minTemperatur:F1}°C - {_maxTemperatur:F1}°C).");
            return false;
        }

        _aktuelleTemperatur = zielTemperatur; // Status verändert sich
        return true;
    }

    public bool Waermer(double schritt = 1.0)
    {
        return SetzeTemperatur(_aktuelleTemperatur + schritt);
    }

    public bool Kaelter(double schritt = 1.0)
    {
        return SetzeTemperatur(_aktuelleTemperatur - schritt);
    }

    public void Einschalten()
    {
        _istEingeschaltet = true;
    }

    public void Ausschalten()
    {
        _istEingeschaltet = false;
    }
}
