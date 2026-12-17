# Modul 320 – Kompetenznachweis M2: Sequenzdiagramme

## 1. Übersicht der umgesetzten Use Cases (PlantUML)

Aus dem bestehenden eigenen C#-Code wurden zwei konkrete Use Cases als UML-Sequenzdiagramme mit PlantUML erstellt und als PNG gerendert:

1. **`BankSimulation_Transfer.puml` / `.png`** (aus `D1/BankSimulation`)
   - **Use Case:** *Transfer zwischen zwei Konten* (Menüpunkt 3, `Konto.UeberweisenAn`)
   - **Beteiligte Objekte:** `Benutzer`, `Program`, `bank : Bank`, `vonKonto : Konto`, `zuKonto : Konto`, `t1 : Transaktion`, `t2 : Transaktion`
   - **Besonderheiten:** zeigt Objekt-zu-Objekt-Aufrufe (`FindeKonto`, `UeberweisenAn`, `Einzahlen`), **Eigenaufruf / Self-Call** (`vonKonto` ruft eigenes `Abheben(...)` auf), **Objekterzeugung** (`create t1`, `create t2`), **Rückgabewerte** (`-->`) sowie eine klare **Alternative** (`alt` / `else`: genug Guthaben vs. zu wenig Guthaben).

2. **`Bibliothek_Ausleihe.puml` / `.png`** (aus `V1/Bibliothekssystem`)
   - **Use Cases:** *Medium ausleihen* (Option 5) & *Nur ausgeliehene Medien mit eigenem Iterator anzeigen* (Option 7)
   - **Beteiligte Objekte:** `Benutzer`, `Program`, `bibliothek : Bibliothek`, `_medien : MedienListe`, `medium : Medium`, `it : AusgelieheneMedienIterator`
   - **Besonderheiten:** zeigt zusätzlich eine **Schleife** (`loop while it.MoveNext()`) sowie den kompletten Lebenszyklus eines Objekts mit **Erzeugung** (`create`) und **Zerstörung / Lebensende** (`destroy` mit `X` am Ende des `using`-Blocks bei `Dispose()`).

---

## 2. Statische vs. dynamische Darstellung (Lernziel)

| Kriterium | Statische Darstellung (z. B. M1: Klassendiagramm) | Dynamische Darstellung (z. B. M2: Sequenzdiagramm) |
| :--- | :--- | :--- |
| **Fokus** | Aufbau und Struktur des Systems | Zeitlicher Ablauf und Kommunikation zur Laufzeit |
| **Elemente** | Klassen, Attribute, Methoden, Beziehungen (`Assoziation`, `Komposition`, `Vererbung`) | Konkrete Objekte (Instanzen), Nachrichten, Aktivierungen, Rückgaben |
| **Zeitfaktor** | Zeitlos (zeigt, was *grundsätzlich* zusammengehört) | Zeitlich geordnet von oben nach unten (zeigt, *wann* und in welcher Reihenfolge etwas passiert) |
| **Anwendungsfall** | Datenmodell & Architektur entwerfen | Einen konkreten **Use Case** Schritt für Schritt nachvollziehen |

---

## 3. Antworten auf die Fragen zur Besprechung

### 1. Wie werden Aufrufe von einem Objekt zu einem anderen dargestellt?
Durch einen **durchgezogenen Pfeil mit ausgefüllter Pfeilspitze** (synchrone Nachricht) von der Lebenslinie des aufrufenden Objekts zur Lebenslinie des empfangenden Objekts. Über dem Pfeil steht der Methodenname inkl. Parameter.
- **PlantUML-Syntax:** `von -> zu : Einzahlen(betrag, "Transfer von ...")`
- **Beispiel im Diagramm:** `Program` ruft `bank.FindeKonto("CH01")` auf, oder `vonKonto` ruft `zuKonto.Einzahlen(...)` auf.

### 2. Was sind Swimlanes?
Der Begriff **Swimlane** („Schwimmbahn“) beschreibt eine vertikale oder horizontale Spalte, die Zuständigkeiten visuell voneinander trennt (im Aktivitätsdiagramm pro Akteur/Abteilung).
Im **Sequenzdiagramm** entspricht dies den Spalten unter den einzelnen Teilnehmern bzw. deren **Lebenslinien (Lifelines)** – der senkrechten gestrichelten Linie unter jedem Objekt (z. B. `Program`, `bank : Bank`, `vonKonto : Konto`). Jede Spalte gehört genau einem Objekt und zeigt, welche Aktionen und Methoden auf diesem Objekt stattfinden.

### 3. Kann ich in einem Sequenzdiagramm sehen, wie lange ein Objekt „lebt“?
**Ja**, auf drei Arten:
1. **Objekterzeugung (`create`):** Ein Objekt, das erst während des Ablaufs erzeugt wird (z. B. `t1 : Transaktion` bei `new Transaktion(...)` oder `it : AusgelieheneMedienIterator`), steht nicht ganz oben, sondern beginnt erst auf der Höhe des Erzeugungs-Pfeils.
2. **Objektzerstörung (`destroy`):** Ein grosses **`X`** am Ende der Lebenslinie markiert das Lebensende eines Objekts (z. B. in `Bibliothek_Ausleihe.png` bei Schritt 30 nach `Dispose()` am Ende des `using`-Blocks).
3. **Aktivierungsbalken (`activate` / `deactivate`):** Das schmale Rechteck auf der Lebenslinie zeigt, während welcher Zeitspanne das Objekt gerade aktiv eine Methode ausführt und auf Antwort wartet.

### 4. Wie kann die Antwort (Return-Value) von einem Objekt dargestellt werden?
Durch einen **gestrichelten Pfeil mit offener Pfeilspitze** zurück zur Lebenslinie des Aufrufers, beschriftet mit dem Rückgabewert oder Rückgabetyp.
- **PlantUML-Syntax:** `bank --> prog : vonKonto` oder `von --> prog : true`

### 5. Wie werden Aufrufe innerhalb desselben Objekts dargestellt?
Durch einen **Selbstaufruf (Self-Call / Self-Message)**: Der Pfeil startet auf der eigenen Lebenslinie, macht einen kleinen Bogen nach rechts und zeigt wieder auf **dieselbe Lebenslinie** zurück. Auf dem Aktivierungsbalken entsteht dabei oft ein zweiter, leicht nach rechts versetzter Balken.
- **PlantUML-Syntax:** `von -> von : Abheben(betrag, "Transfer an ...")`
- **Beispiel im Code:** In `Konto.UeberweisenAn(...)` ruft das Objekt `vonKonto` seine eigene Methode `Abheben(...)` auf (`D1/BankSimulation/Konto.cs`).

### 6. Wie kann ich eine alternative Sequenz im Diagramm zeigen?
Mit einem **kombinierten Fragment `alt`** (*Alternative*), das den bedingten Bereich einrahmt. Die einzelnen Zweige werden durch eine gestrichelte waagerechte Linie getrennt (`else`), und jeder Zweig erhält eine Bedingung (Guard) in eckigen Klammern, z. B. `[genug Guthaben (200 <= _kontostand)]` und `[zu wenig Guthaben (200 > _kontostand)]`.
- **PlantUML-Syntax:**
  ```plantuml
  alt [Bedingung erfüllt]
      ...
  else [Bedingung nicht erfüllt]
      ...
  end
  ```
- *(Hinweis: Für eine optionale Ausführung ohne `else`-Zweig verwendet man `opt`, für Wiederholungen `loop` wie beim Iterator in `Bibliothek_Ausleihe.puml`.)*

---

## 4. Fun Fact: Recherche zu ELIZA

- **Erfinder & Jahr:** **Joseph Weizenbaum** (1964–1966 am MIT).
- **Was ist ELIZA?** Eines der ersten Programme für natürliche Sprachverarbeitung (NLP) und damit ein Vorläufer heutiger Chatbots. Die bekannteste Variante (Skript **`DOCTOR`**) simulierte ein Gespräch mit einem Psychotherapeuten nach Carl Rogers.
- **Wie funktionierte es?** ELIZA hatte **kein echtes Sprachverständnis** und keine moderne KI/Machine Learning, sondern arbeitete mit einem **festen Regelwerk (Pattern Matching & Textersetzung)**:
  1. Das Programm suchte in der Benutzereingabe nach bestimmten **Schlüsselwörtern** (z. B. *„Mutter“*, *„immer“*, *„Computer“*).
  2. Wurde ein Schlüsselwort gefunden, griff eine passende Regel und formte den Satz oft als Gegenfrage um (z. B. *„Ich bin traurig“* → *„Warum sind Sie traurig?“*).
  3. Wurde kein Schlüsselwort erkannt, antwortete ELIZA mit einer allgemeinen Standardfloskel (z. B. *„Bitte fahren Sie fort“*).
- **Zusammenhang mit der Tech-Support App:** Die `TechSupportApp` funktioniert nach exakt demselben Prinzip: Ein `InputReader` liest die Eingabe, und ein `Responder` sucht nach bekannten Schlüsselwörtern in einer `HashMap`. Bei einem Treffer gibt er die hinterlegte Antwort zurück, sonst eine zufällige Standardantwort.
