using Bibliothekssystem;

Console.WriteLine("=== Modul 320 - Handlungsziel V1 (Serie B) in C# ===\n");

// 1-4: Objekte der Vererbungshierarchie erstellen (Buch, Zeitschrift, DVD)
Buch buch1 = new Buch("Der Schatten des Windes", 2001, "B-001", "Carlos Ruiz Zafón", "978-3-518-45800-6");
Buch buch2 = new Buch("Clean Code", 2008, "B-002", "Robert C. Martin", "978-0-132-35088-4");
Zeitschrift zeitschrift1 = new Zeitschrift("c't Magazin", 2026, "Z-001", 12, "Juni");
DVD dvd1 = new DVD("Inception", 2010, "D-001", 148, "Christopher Nolan");
EBook ebook1 = new EBook("C# 14 Grundlagen", 2026, "E-001", 14.5, "PDF");

// Aufgabe 3: Gemeinsame Methoden aus Medium auf Buch, Zeitschrift und DVD testen
Console.WriteLine("--- Test Aufgabe 3 & 4: Geerbte Methoden (Ausleihen / Zurückgeben) ---");
buch1.Ausleihen();
dvd1.Ausleihen();
Console.WriteLine($"{buch1.GetTitel()} ausgeliehen? {buch1.IsAusgeliehen()}");
Console.WriteLine($"{zeitschrift1.GetTitel()} ausgeliehen? {zeitschrift1.IsAusgeliehen()}");
Console.WriteLine($"{dvd1.GetTitel()} ausgeliehen? {dvd1.IsAusgeliehen()}");

// Aufgabe 5 & 6: Alle Medientypen in dieselbe Bibliothek / MedienListe einfügen
Bibliothek bibliothek = new Bibliothek();
bibliothek.Hinzufuegen(buch1);
bibliothek.Hinzufuegen(buch2);
bibliothek.Hinzufuegen(zeitschrift1);
bibliothek.Hinzufuegen(dvd1);
bibliothek.Hinzufuegen(ebook1);

Console.WriteLine($"\n--- Test Aufgabe 5: Bibliotheksverwaltung (Anzahl: {bibliothek.AnzahlMedien()}) ---");
Medium? gesucht = bibliothek.Suchen("D-001");
Console.WriteLine("Gesucht (D-001): " + (gesucht != null ? gesucht.Beschreibung() : "nicht gefunden"));

// Aufgabe 7: Standard-Iterator (IEnumerator<Medium>) über MedienListe verwenden
Console.WriteLine("\n--- Test Aufgabe 7: Alle Medien über Standard-Iterator ---");
MedienListe medienListe = bibliothek.GetMedienListe();
using (IEnumerator<Medium> iterator = medienListe.GetEnumerator())
{
    while (iterator.MoveNext())
    {
        Medium medium = iterator.Current;
        Console.WriteLine("  - " + medium.Beschreibung());
    }
}

// Aufgabe 8: Eigener Iterator nur für ausgeliehene Medien
Console.WriteLine("\n--- Test Aufgabe 8: Eigener Iterator (nur ausgeliehene Medien) ---");
using (IEnumerator<Medium> ausgeliehenIterator = new AusgelieheneMedienIterator(medienListe))
{
    while (ausgeliehenIterator.MoveNext())
    {
        Medium medium = ausgeliehenIterator.Current;
        Console.WriteLine("  [AUSGELIEHEN] " + medium.GetTitel() + " (" + medium.GetInventarnummer() + ")");
    }
}

// Aufgabe 9: E-Book-Verhalten demonstrieren
Console.WriteLine("\n--- Test Aufgabe 9: E-Book ---");
ebook1.Ausleihen();
Console.WriteLine($"{ebook1.GetTitel()} ausgeliehen? {ebook1.IsAusgeliehen()}");

// Entfernen testen
bibliothek.Entfernen("Z-001");
Console.WriteLine($"\nNach Entfernen von Z-001 -> Anzahl Medien: {bibliothek.AnzahlMedien()}");
