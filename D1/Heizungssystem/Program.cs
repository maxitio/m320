using Heizungssystem;

ZentraleSteuerung zentrale = new ZentraleSteuerung("Einfamilienhaus M320");

// Objekte instanziieren (mit unterschiedlichen Limiten pro Raum)
zentrale.RaumHinzufuegen(new Raum("Wohnzimmer", 21.5, 16.0, 26.0));
zentrale.RaumHinzufuegen(new Raum("Schlafzimmer", 18.0, 14.0, 22.0));
zentrale.RaumHinzufuegen(new Raum("Badezimmer", 23.0, 18.0, 28.0));

bool aktiv = true;
while (aktiv)
{
    zentrale.AlleRaeumeAnzeigen();
    Console.WriteLine("1) Zieltemperatur für einen Raum setzen");
    Console.WriteLine("2) Raum um +1.0°C wärmer stellen");
    Console.WriteLine("3) Raum um -1.0°C kälter stellen");
    Console.WriteLine("4) Heizung eines Raums EIN/AUS schalten");
    Console.WriteLine("5) Sparmodus (alle Räume auf 17.0°C)");
    Console.WriteLine("0) Beenden");
    Console.Write("Auswahl: ");
    string? auswahl = Console.ReadLine();

    switch (auswahl)
    {
        case "1":
            Raum? r1 = WaehleRaum(zentrale);
            if (r1 != null)
            {
                Console.Write("Neue Zieltemperatur (°C): ");
                if (double.TryParse(Console.ReadLine(), out double ziel))
                {
                    if (r1.ReguliereTemperatur(ziel))
                        Console.WriteLine($"Temperatur in {r1.Name} auf {r1.HoleTemperatur():F1}°C gesetzt.");
                }
                else
                {
                    Console.WriteLine("Ungültige Zahl.");
                }
            }
            break;

        case "2":
            Raum? r2 = WaehleRaum(zentrale);
            if (r2 != null && r2.TemperaturErhoehen(1.0))
                Console.WriteLine($"{r2.Name} neu auf {r2.HoleTemperatur():F1}°C.");
            break;

        case "3":
            Raum? r3 = WaehleRaum(zentrale);
            if (r3 != null && r3.TemperaturSenken(1.0))
                Console.WriteLine($"{r3.Name} neu auf {r3.HoleTemperatur():F1}°C.");
            break;

        case "4":
            Raum? r4 = WaehleRaum(zentrale);
            if (r4 != null)
            {
                bool neuerStatus = !r4.IstHeizungAktiv();
                r4.HeizungSchalten(neuerStatus);
                Console.WriteLine($"Heizung in {r4.Name} wurde {(neuerStatus ? "EIN" : "AUS")}geschaltet.");
            }
            break;

        case "5":
            zentrale.SparmodusAktivieren(17.0);
            break;

        case "0":
            aktiv = false;
            break;

        default:
            Console.WriteLine("Ungültige Auswahl.");
            break;
    }
}

static Raum? WaehleRaum(ZentraleSteuerung zentrale)
{
    Console.Write("Raumname (z.B. Wohnzimmer, Schlafzimmer, Badezimmer): ");
    string? name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name)) return null;

    Raum? raum = zentrale.FindeRaum(name.Trim());
    if (raum == null)
        Console.WriteLine("Raum nicht gefunden.");
    return raum;
}
