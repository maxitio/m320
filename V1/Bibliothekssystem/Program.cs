using Bibliothekssystem;

Bibliothek bibliothek = new Bibliothek();

// Startdaten
bibliothek.Hinzufuegen(new Buch("Der Schatten des Windes", 2001, "B-001", "Carlos Ruiz Zafón", "978-3-518-45800-6"));
bibliothek.Hinzufuegen(new Buch("Clean Code", 2008, "B-002", "Robert C. Martin", "978-0-132-35088-4"));
bibliothek.Hinzufuegen(new Zeitschrift("c't Magazin", 2026, "Z-001", 12, "Juni"));
bibliothek.Hinzufuegen(new DVD("Inception", 2010, "D-001", 148, "Christopher Nolan"));
bibliothek.Hinzufuegen(new EBook("C# 14 Grundlagen", 2026, "E-001", 14.5, "PDF"));

bool aktiv = true;
while (aktiv)
{
    Console.WriteLine("\n===== Bibliothek - Modul 320 V1 =====");
    Console.WriteLine($"Medien im Bestand: {bibliothek.AnzahlMedien()}");
    Console.WriteLine("1) Alle Medien anzeigen (Standard-Iterator)");
    Console.WriteLine("2) Medium hinzufügen (Buch / Zeitschrift / DVD / E-Book)");
    Console.WriteLine("3) Medium suchen (Inventarnummer)");
    Console.WriteLine("4) Medium entfernen");
    Console.WriteLine("5) Medium ausleihen");
    Console.WriteLine("6) Medium zurückgeben");
    Console.WriteLine("7) Nur ausgeliehene Medien (eigener Iterator)");
    Console.WriteLine("8) Alle Medien mit foreach");
    Console.WriteLine("0) Beenden");
    Console.Write("Auswahl: ");

    switch (Console.ReadLine())
    {
        case "1":
            using (IEnumerator<Medium> it = bibliothek.GetMedienListe().GetEnumerator())
            {
                while (it.MoveNext())
                    Console.WriteLine("  - " + it.Current.Beschreibung());
            }
            break;

        case "2":
            HinzufuegenDialog(bibliothek);
            break;

        case "3":
            Medium? gefunden = bibliothek.Suchen(Frage("Inventarnummer: "));
            Console.WriteLine(gefunden != null ? gefunden.Beschreibung() : "Nicht gefunden.");
            break;

        case "4":
            string nrEntf = Frage("Inventarnummer: ");
            if (bibliothek.Suchen(nrEntf) == null) Console.WriteLine("Nicht gefunden.");
            else { bibliothek.Entfernen(nrEntf); Console.WriteLine("Entfernt."); }
            break;

        case "5":
            Medium? m1 = bibliothek.Suchen(Frage("Inventarnummer: "));
            if (m1 == null) Console.WriteLine("Nicht gefunden.");
            else { m1.Ausleihen(); Console.WriteLine(m1.Beschreibung()); }
            break;

        case "6":
            Medium? m2 = bibliothek.Suchen(Frage("Inventarnummer: "));
            if (m2 == null) Console.WriteLine("Nicht gefunden.");
            else { m2.Zurueckgeben(); Console.WriteLine(m2.Beschreibung()); }
            break;

        case "7":
            int anzahl = 0;
            using (IEnumerator<Medium> it = new AusgelieheneMedienIterator(bibliothek.GetMedienListe()))
            {
                while (it.MoveNext())
                {
                    anzahl++;
                    Console.WriteLine("  [AUSGELIEHEN] " + it.Current.Beschreibung());
                }
            }
            if (anzahl == 0) Console.WriteLine("Keine ausgeliehenen Medien.");
            break;

        case "8":
            foreach (Medium medium in bibliothek.GetMedienListe())
                Console.WriteLine("  - " + medium.GetTitel());
            break;

        case "0":
            aktiv = false;
            break;

        default:
            Console.WriteLine("Ungültige Auswahl.");
            break;
    }
}

static string Frage(string text)
{
    Console.Write(text);
    return (Console.ReadLine() ?? "").Trim();
}

static int FrageZahl(string text)
{
    int wert;
    while (!int.TryParse(Frage(text), out wert))
        Console.WriteLine("Bitte eine ganze Zahl eingeben.");
    return wert;
}

static void HinzufuegenDialog(Bibliothek bibliothek)
{
    Console.WriteLine("Typ: 1) Buch  2) Zeitschrift  3) DVD  4) E-Book");
    string typ = Frage("Typ: ");
    if (typ is not ("1" or "2" or "3" or "4"))
    {
        Console.WriteLine("Ungültiger Typ.");
        return;
    }

    string titel = Frage("Titel: ");
    int jahr = FrageZahl("Erscheinungsjahr: ");
    string nr = Frage("Inventarnummer: ");

    Medium neu;
    switch (typ)
    {
        case "1":
            neu = new Buch(titel, jahr, nr, Frage("Autor: "), Frage("ISBN: "));
            break;
        case "2":
            neu = new Zeitschrift(titel, jahr, nr, FrageZahl("Ausgabe: "), Frage("Monat: "));
            break;
        case "3":
            neu = new DVD(titel, jahr, nr, FrageZahl("Laufzeit (Min): "), Frage("Regisseur: "));
            break;
        default:
            double groesse;
            while (!double.TryParse(Frage("Dateigrösse (MB): "), out groesse))
                Console.WriteLine("Bitte eine Zahl eingeben.");
            neu = new EBook(titel, jahr, nr, groesse, Frage("Dateiformat: "));
            break;
    }

    try
    {
        bibliothek.Hinzufuegen(neu);
        Console.WriteLine("Hinzugefügt: " + neu.Beschreibung());
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine("Fehler: " + ex.Message);
    }
}
