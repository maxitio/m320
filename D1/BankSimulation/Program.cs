using BankSimulation;

Bank bank = new Bank("M320 Beispielbank");

// Objekte instanziieren
Konto kontoAnna = new Konto("CH01", "Anna Keller", 1000.00m);
Konto kontoLuca = new Konto("CH02", "Luca Meier", 500.00m);
Konto kontoSparkonto = new Konto("CH03", "Anna Sparkonto", 2500.00m);

bank.KontoHinzufuegen(kontoAnna);
bank.KontoHinzufuegen(kontoLuca);
bank.KontoHinzufuegen(kontoSparkonto);

bool aktiv = true;
while (aktiv)
{
    bank.ZeigeAlleKonten();
    Console.WriteLine("1) Einzahlen");
    Console.WriteLine("2) Abheben");
    Console.WriteLine("3) Transfer zwischen zwei Konten");
    Console.WriteLine("4) Transaktions-History anzeigen");
    Console.WriteLine("0) Beenden");
    Console.Write("Auswahl: ");
    string? auswahl = Console.ReadLine();

    switch (auswahl)
    {
        case "1":
            Konto? einzahlenKonto = WaehleKonto(bank, "Kontonummer (z.B. CH01): ");
            if (einzahlenKonto != null && LeseBetrag(out decimal betragEin))
            {
                if (einzahlenKonto.Einzahlen(betragEin))
                    Console.WriteLine($"Erfolgreich {betragEin:F2} CHF eingezahlt.");
            }
            break;

        case "2":
            Konto? abhebenKonto = WaehleKonto(bank, "Kontonummer (z.B. CH01): ");
            if (abhebenKonto != null && LeseBetrag(out decimal betragAus))
            {
                if (abhebenKonto.Abheben(betragAus))
                    Console.WriteLine($"Erfolgreich {betragAus:F2} CHF abgehoben.");
            }
            break;

        case "3":
            Konto? vonKonto = WaehleKonto(bank, "Quellkonto (z.B. CH01): ");
            Konto? zuKonto = WaehleKonto(bank, "Zielkonto  (z.B. CH02): ");
            if (vonKonto != null && zuKonto != null && LeseBetrag(out decimal transferBetrag))
            {
                if (vonKonto.UeberweisenAn(zuKonto, transferBetrag))
                    Console.WriteLine($"Transfer von {transferBetrag:F2} CHF erfolgreich durchgeführt.");
            }
            break;

        case "4":
            Konto? historyKonto = WaehleKonto(bank, "Kontonummer für History (z.B. CH01): ");
            historyKonto?.ZeigeHistory();
            break;

        case "0":
            aktiv = false;
            break;

        default:
            Console.WriteLine("Ungültige Auswahl.");
            break;
    }
}

static Konto? WaehleKonto(Bank bank, string prompt)
{
    Console.Write(prompt);
    string? nr = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(nr)) return null;

    Konto? konto = bank.FindeKonto(nr.Trim());
    if (konto == null)
        Console.WriteLine("Konto nicht gefunden.");
    return konto;
}

static bool LeseBetrag(out decimal betrag)
{
    Console.Write("Betrag in CHF: ");
    if (decimal.TryParse(Console.ReadLine(), out betrag))
        return true;

    Console.WriteLine("Ungültige Zahl.");
    return false;
}
