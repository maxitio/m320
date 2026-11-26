namespace BankSimulation;

public class Transaktion
{
    // Private Attribute -> von aussen nicht direkt veränderbar (Datenkapselung)
    private readonly DateTime _zeitpunkt;
    private readonly string _typ;
    private readonly decimal _betrag;
    private readonly string _beschreibung;

    public Transaktion(string typ, decimal betrag, string beschreibung)
    {
        _zeitpunkt = DateTime.Now;
        _typ = typ;
        _betrag = betrag;
        _beschreibung = beschreibung;
    }

    // Nur Lesezugriff (Getter) nach aussen
    public DateTime Zeitpunkt => _zeitpunkt;
    public string Typ => _typ;
    public decimal Betrag => _betrag;
    public string Beschreibung => _beschreibung;

    public string AlsText()
    {
        return $"[{_zeitpunkt:HH:mm:ss}] {_typ,-12} | {_betrag,8:F2} CHF | {_beschreibung}";
    }
}
