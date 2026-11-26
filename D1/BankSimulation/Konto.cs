namespace BankSimulation;

public class Konto
{
    // Private Attribute (Datenkapselung)
    private readonly string _kontoNummer;
    private readonly string _inhaber;
    private decimal _kontostand; // Primitiver/Wert-Datentyp, repräsentiert den Zustand
    private readonly List<Transaktion> _history; // Komplexer Datentyp (Referenztyp)

    public Konto(string kontoNummer, string inhaber, decimal startguthaben = 0m)
    {
        _kontoNummer = kontoNummer;
        _inhaber = inhaber;
        _kontostand = startguthaben >= 0 ? startguthaben : 0m;
        _history = new List<Transaktion>();

        if (_kontostand > 0)
        {
            _history.Add(new Transaktion("Eröffnung", _kontostand, "Startguthaben"));
        }
    }

    // Nur lesbare Properties -> Kontostand kann NICHT von aussen direkt überschrieben werden
    public string KontoNummer => _kontoNummer;
    public string Inhaber => _inhaber;
    public decimal Kontostand => _kontostand;

    // Zustandsänderung über kontrollierte Methode
    public bool Einzahlen(decimal betrag, string beschreibung = "Bareinzahlung")
    {
        if (betrag <= 0)
        {
            Console.WriteLine("Fehler: Der Einzahlungsbetrag muss grösser als 0 sein.");
            return false;
        }

        _kontostand += betrag; // Zustand des Objekts ändert sich
        _history.Add(new Transaktion("Einzahlung", betrag, beschreibung));
        return true;
    }

    // Zustandsänderung mit Prüfung (Validierung)
    public bool Abheben(decimal betrag, string beschreibung = "Barabhebung")
    {
        if (betrag <= 0)
        {
            Console.WriteLine("Fehler: Der Betrag muss grösser als 0 sein.");
            return false;
        }

        if (betrag > _kontostand)
        {
            Console.WriteLine($"Fehler: Nicht genügend Guthaben auf Konto {_kontoNummer} (Stand: {_kontostand:F2} CHF).");
            return false;
        }

        _kontostand -= betrag; // Zustand des Objekts ändert sich
        _history.Add(new Transaktion("Abhebung", -betrag, beschreibung));
        return true;
    }

    // Kommunikation zwischen zwei Konto-Objekten mit Werteübergabe
    public bool UeberweisenAn(Konto empfaenger, decimal betrag)
    {
        if (empfaenger == null)
        {
            Console.WriteLine("Fehler: Empfängerkonto existiert nicht.");
            return false;
        }

        if (empfaenger == this)
        {
            Console.WriteLine("Fehler: Überweisung auf dasselbe Konto nicht möglich.");
            return false;
        }

        if (!Abheben(betrag, $"Transfer an {empfaenger.Inhaber} ({empfaenger.KontoNummer})"))
        {
            return false;
        }

        // Methodenaufruf auf dem anderen Objekt (empfaenger) mit Übergabe von Werten
        empfaenger.Einzahlen(betrag, $"Transfer von {_inhaber} ({_kontoNummer})");
        return true;
    }

    public void ZeigeHistory()
    {
        Console.WriteLine($"\n--- Transaktions-History: {_inhaber} ({_kontoNummer}) ---");
        if (_history.Count == 0)
        {
            Console.WriteLine("Noch keine Transaktionen vorhanden.");
        }
        else
        {
            foreach (Transaktion t in _history)
            {
                Console.WriteLine(t.AlsText());
            }
        }
        Console.WriteLine($"Aktueller Kontostand: {_kontostand:F2} CHF\n");
    }
}
