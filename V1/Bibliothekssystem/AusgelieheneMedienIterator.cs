using System.Collections;

namespace Bibliothekssystem;

// Aufgabe 8: Eigener Iterator, der nur ausgeliehene Medien liefert
// C#-Äquivalent zu Javas "implements Iterator<Medium>": IEnumerator<Medium>
public class AusgelieheneMedienIterator : IEnumerator<Medium>
{
    private readonly MedienListe _medien;
    private int _index = -1;

    public AusgelieheneMedienIterator(MedienListe medien)
    {
        _medien = medien;
    }

    // Entspricht next() in Java (liefert das aktuelle Element)
    public Medium Current
    {
        get
        {
            if (_index < 0 || _index >= _medien.Count)
            {
                throw new InvalidOperationException("Kein aktuelles Element vorhanden.");
            }
            return _medien[_index];
        }
    }

    object IEnumerator.Current => Current;

    // Entspricht hasNext() + Weiterschalten in Java: springt direkt zum nächsten ausgeliehenen Medium
    public bool MoveNext()
    {
        while (++_index < _medien.Count)
        {
            if (_medien[_index].IsAusgeliehen())
            {
                return true;
            }
        }
        return false;
    }

    public void Reset()
    {
        _index = -1;
    }

    public void Dispose()
    {
        // Keine nicht verwalteten Ressourcen freizugeben
    }
}
