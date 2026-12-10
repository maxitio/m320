namespace Bibliothekssystem;

// Aufgabe 9: Neue Anforderung E-Book
// Zeigt das Design-Problem: EBook erbt Ausleihen()/Zurueckgeben() von Medium,
// obwohl ein E-Book nicht physisch ausgeliehen werden kann!
public class EBook : Medium
{
    private readonly double _dateigroesseInMB;
    private readonly string _dateiformat;

    public EBook(string titel, int erscheinungsjahr, string inventarnummer, double dateigroesseInMB, string dateiformat)
        : base(titel, erscheinungsjahr, inventarnummer)
    {
        _dateigroesseInMB = dateigroesseInMB;
        _dateiformat = dateiformat;
    }

    public double GetDateigroesseInMB() => _dateigroesseInMB;
    public string GetDateiformat() => _dateiformat;

    // Problematische geerbte Methoden (siehe Antworten zu Frage 14-17):
    public override void Ausleihen()
    {
        Console.WriteLine($"Hinweis: E-Book '{GetTitel()}' kann nicht physisch ausgeliehen werden (nur digitaler Zugriff).");
    }

    public override void Zurueckgeben()
    {
        Console.WriteLine($"Hinweis: E-Book '{GetTitel()}' muss nicht physisch zurückgegeben werden.");
    }

    public override string Beschreibung()
    {
        return $"E-Book: [{GetInventarnummer()}] {GetTitel()} ({GetErscheinungsjahr()}) | {_dateiformat}, {_dateigroesseInMB:F1} MB";
    }
}
