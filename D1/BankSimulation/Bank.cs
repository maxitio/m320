namespace BankSimulation;

public class Bank
{
    private readonly string _name;
    private readonly List<Konto> _konten;

    public Bank(string name)
    {
        _name = name;
        _konten = new List<Konto>();
    }

    public string Name => _name;

    public void KontoHinzufuegen(Konto konto)
    {
        _konten.Add(konto);
    }

    public Konto? FindeKonto(string kontoNummer)
    {
        return _konten.FirstOrDefault(k => k.KontoNummer.Equals(kontoNummer, StringComparison.OrdinalIgnoreCase));
    }

    public void ZeigeAlleKonten()
    {
        Console.WriteLine($"\n=== {_name} - Kontenübersicht ===");
        foreach (Konto k in _konten)
        {
            Console.WriteLine($"  {k.KontoNummer} | {k.Inhaber,-15} | Stand: {k.Kontostand,10:F2} CHF");
        }
        Console.WriteLine();
    }
}
