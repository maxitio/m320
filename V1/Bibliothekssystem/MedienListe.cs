using System.Collections.ObjectModel;

namespace Bibliothekssystem;

// Aufgabe 6: Eigene MedienListe auf Basis einer bestehenden Bibliotheksklasse
// C#-Äquivalent zu Javas "AbstractList<Medium>": Collection<Medium> aus System.Collections.ObjectModel.
// Collection<Medium> kapselt intern eine IList<Medium> (standardmässig List<Medium>) und stellt
// Count, Indexer [index], Add, Remove, Contains, GetEnumerator() (für foreach/Iterator) bereit.
public class MedienListe : Collection<Medium>
{
    public MedienListe() : base(new List<Medium>())
    {
    }

    // Sinnvolle Erweiterung beim Hinzufügen (wird von Add(...) automatisch aufgerufen)
    protected override void InsertItem(int index, Medium item)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item), "Medium darf nicht null sein.");
        }

        // Doppelte Inventarnummern verhindern
        foreach (Medium m in Items)
        {
            if (m.GetInventarnummer().Equals(item.GetInventarnummer(), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Inventarnummer '{item.GetInventarnummer()}' existiert bereits.");
            }
        }

        base.InsertItem(index, item);
    }

    // Hilfsmethoden analog zu get(int index) und size() aus der Aufgabenstellung
    public Medium Get(int index) => this[index];
    public int Size() => Count;
}
