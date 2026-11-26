namespace Heizungssystem;

public class Raum
{
    private readonly string _name;
    private readonly Heizung _heizung; // Komplexer Datentyp (Komposition: Raum hat eine Heizung)

    public Raum(string name, double startTemperatur, double minTemp = 15.0, double maxTemp = 28.0)
    {
        _name = name;
        _heizung = new Heizung(startTemperatur, minTemp, maxTemp);
    }

    public string Name => _name;

    // Delegation / Objektkommunikation an das Heizung-Objekt
    public double HoleTemperatur() => _heizung.AktuelleTemperatur;
    public bool IstHeizungAktiv() => _heizung.IstEingeschaltet;

    public bool ReguliereTemperatur(double neueTemperatur)
    {
        // Wert (neueTemperatur) wird an das Heizung-Objekt weitergegeben
        return _heizung.SetzeTemperatur(neueTemperatur);
    }

    public bool TemperaturErhoehen(double grad) => _heizung.Waermer(grad);
    public bool TemperaturSenken(double grad) => _heizung.Kaelter(grad);

    public void HeizungSchalten(bool einschalten)
    {
        if (einschalten) _heizung.Einschalten();
        else _heizung.Ausschalten();
    }

    public string StatusText()
    {
        string zustand = _heizung.IstEingeschaltet ? "EIN" : "AUS";
        return $"{_name,-15} | Status: {zustand,-3} | Temp: {_heizung.AktuelleTemperatur,5:F1}°C (Limit: {_heizung.MinTemperatur:F0}-{_heizung.MaxTemperatur:F0}°C)";
    }
}
