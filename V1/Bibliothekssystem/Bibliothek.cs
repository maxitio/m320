namespace Bibliothekssystem;

// Aufgabe 5 & 6: Bibliotheksverwaltung mit eigener MedienListe
public class Bibliothek
{
    private readonly MedienListe _medien;

    public Bibliothek()
    {
        _medien = new MedienListe();
    }

    public MedienListe GetMedienListe() => _medien;

    public void Hinzufuegen(Medium medium)
    {
        _medien.Add(medium);
    }

    public Medium? Suchen(string inventarnummer)
    {
        foreach (Medium medium in _medien)
        {
            if (medium.GetInventarnummer().Equals(inventarnummer, StringComparison.OrdinalIgnoreCase))
            {
                return medium;
            }
        }
        return null;
    }

    public void Entfernen(string inventarnummer)
    {
        Medium? gefunden = Suchen(inventarnummer);
        if (gefunden != null)
        {
            _medien.Remove(gefunden);
        }
    }

    public int AnzahlMedien()
    {
        return _medien.Size();
    }
}
