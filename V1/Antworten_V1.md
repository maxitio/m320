# Modul 320 – Handlungsziel V1 (Serie B): Antworten

> **Hinweis zur Umsetzung in C#:**  
> Das Aufgabenblatt nutzt Java-Begriffe (`extends`, `super(...)`, `ArrayList<T>`, `AbstractList<T>`, `Iterator<T>`). In unserer C#-Lösung entsprechen diese:
> - `extends` → `:` (Vererbung)
> - `super(...)` → `base(...)`
> - `ArrayList<Medium>` → `List<Medium>`
> - `AbstractList<Medium>` → `Collection<Medium>` (aus `System.Collections.ObjectModel`)
> - `Iterator<Medium>` (`hasNext()` / `next()`) → `IEnumerator<Medium>` (`MoveNext()` / `Current`)

---

## 2. Einfache Hierarchie implementieren

1. **Welche Attribute gehören in `Medium`?**  
   Alle gemeinsamen Attribute aller Medientypen: `titel`, `erscheinungsjahr`, `inventarnummer` und `ausgeliehen` (`bool`).

2. **Welche Attribute müssen in den Subklassen bleiben?**  
   Nur die typ-spezifischen Attribute:
   - `Buch`: `autor`, `isbn`
   - `Zeitschrift`: `ausgabe`, `monat`

3. **Was wurde durch die Hierarchie gegenüber der ersten Lösung vereinfacht?**  
   Der doppelte Code (Attribute, Konstruktor-Initialisierung, Getter sowie `Ausleihen()`/`Zurueckgeben()`) existiert nur noch einmal in `Medium`. Änderungen oder Fehlerbehebungen müssen nur noch an einer zentralen Stelle gemacht werden (DRY-Prinzip – *Don't Repeat Yourself*).

---

## 4. Neue Anforderung: DVD

4. **Wo muss die neue Klasse eingehängt werden?**  
   Direkt als neue Subklasse von `Medium` (`public class DVD : Medium` bzw. `extends Medium`).

5. **Welche Teile können direkt wiederverwendet werden?**  
   Alle Attribute (`titel`, `erscheinungsjahr`, `inventarnummer`, `ausgeliehen`), der Konstruktor von `Medium` (via `base(...)` / `super(...)`) sowie sämtliche Methoden (`GetTitel()`, `GetInventarnummer()`, `IsAusgeliehen()`, `Ausleihen()`, `Zurueckgeben()`).

6. **Welche bestehenden Klassen mussten angepasst werden?**  
   **Keine.** Weder `Medium` noch `Buch` oder `Zeitschrift` mussten geändert werden.

7. **Warum zeigt diese Erweiterung einen Vorteil der Vererbung?**  
   Neue Medientypen können mit minimalem Aufwand hinzugefügt werden, ohne bestehenden, getesteten Code anzufassen (Erweiterbarkeit / *Open-Closed-Prinzip*). Zudem können `DVD`-Objekte dank Polymorphie direkt überall dort verwendet werden, wo ein `Medium` erwartet wird (z. B. in `Bibliothek`).

---

## 6. Neue Anforderung: eine eigene Liste (`MedienListe`)

8. **Warum müssen `get(...)` und `size()` implementiert werden?**  
   In Java sind `get(int index)` und `size()` in `AbstractList` als `abstract` definiert – ohne diese beiden Methoden weiss die Basisklasse nicht, wie sie auf Elemente zugreifen oder wie viele Elemente sie enthält. (In C# liefert `Collection<T>` diese Basis direkt über eine gekapselte `IList<T>`, und man überschreibt z. B. `InsertItem` für eigene Regeln beim `Add(...)`.)

9. **Welche Funktionalität erhalten Sie bereits durch `AbstractList` (bzw. `Collection<T>` in C#)?**  
   Standard-Listenoperationen wie `Contains`, `IndexOf`, `Remove`, `Clear`, `ToArray`, `Equals`/`GetHashCode` (Java) sowie insbesondere `iterator()` / `GetEnumerator()` (und damit die `foreach`-Schleife).

10. **Warum ist es nicht notwendig, alle Methoden von `List` selbst neu zu programmieren?**  
    Weil die abstrakte Bibliotheksklasse (`AbstractList` in Java bzw. `Collection<T>` in C#) diese Methoden bereits allgemein mithilfe der Grundoperationen (`get`/`size` bzw. der internen `Items`-Liste) implementiert hat und sie durch Vererbung weitergegeben werden.

---

## 7. Iterator verwenden

11. **Woher stammt die Methode `iterator()` (C#: `GetEnumerator()`)?**  
    Sie ist im Interface `Iterable<T>` (C#: `IEnumerable<T>`) vorgeschrieben, das von `List<T>` geerbt wird, und wird in `AbstractList<T>` (C#: `Collection<T>`) bereits fertig implementiert.

12. **Warum funktioniert sie, obwohl Sie in `MedienListe` keinen eigenen Iterator programmiert haben?**  
    Weil `MedienListe` die fertige Implementierung von `AbstractList<Medium>` (C#: `Collection<Medium>`) erbt, welche intern einfach über die Indizes `0` bis `size()-1` bzw. über die gekapselte Liste iteriert.

13. **Welche Rolle spielen dabei `AbstractList` und `Iterable`/`List`?**  
    - `Iterable` / `List` (C#: `IEnumerable<T>` / `IList<T>`) sind **Interfaces (Verträge)**: Sie legen fest, *welche* Methoden vorhanden sein müssen (z. B. `iterator()` / `GetEnumerator()`), damit u. a. `foreach` funktioniert.
    - `AbstractList` (C#: `Collection<T>`) ist eine **Basisklasse**, die diesen Vertrag bereits grösstenteils mit wiederverwendbarem Standardcode ausfüllt.

---

## 9. Neue Anforderung: E-Book

14. **Welche Teile der Superklasse passen weiterhin?**  
    Die allgemeinen Metadaten: `titel`, `erscheinungsjahr`, `inventarnummer` sowie `GetTitel()`, `GetInventarnummer()`.

15. **Welche geerbte Funktionalität ist möglicherweise problematisch?**  
    `ausgeliehen`, `IsAusgeliehen()`, `Ausleihen()` und `Zurueckgeben()` passen nicht zu einem E-Book, weil ein E-Book nicht physisch ausgeliehen wird (es kann z. B. beliebig oft heruntergeladen oder parallel gelesen werden). Ein erzwungenes Überschreiben mit einer leeren Methode oder Fehlermeldung verletzt das **Liskovsche Substitutionsprinzip (LSP)**.

16. **Würden Sie die Hierarchie verändern? Falls ja: wie?**  
    **Ja.** Zwei saubere Lösungen:
    - **Mit Zwischenklasse:** `Medium` enthält nur `titel`, `erscheinungsjahr`, `inventarnummer`. Darunter gibt es `PhysischesMedium : Medium` (mit `ausgeliehen`, `Ausleihen()`, `Zurueckgeben()` → davon erben `Buch`, `Zeitschrift`, `DVD`) und `EBook : Medium` (mit `dateigroesse`, `dateiformat`).
    - **Mit Interface:** `Medium` enthält nur die Basisdaten, und physische Medien implementieren zusätzlich das Interface `IAusleihbar` (`Ausleihen()`, `Zurueckgeben()`, `IsAusgeliehen()`).

17. **Wann wird eine bestehende Hierarchie durch neue Anforderungen unpraktisch?**  
    Sobald neue Subklassen Methoden oder Attribute erben müssen, die für sie fachlich keinen Sinn ergeben („erzwungene Vererbung“), sodass Methoden leer überschrieben oder mit Ausnahmen blockiert werden müssen.

---

## 10. Fehleranalyse

18. **Kompiliert die Klasse?**  
    **Nein**, sie kompiliert nicht.

19. **Warum verlangt `AbstractList` bestimmte Methoden?**  
    Weil `AbstractList` ein unvollständiges Gerüst (Template) ist: Seine fertigen Methoden (z. B. `iterator()`, `contains()`, `indexOf()`) rufen intern `get()` und `size()` auf. Ohne deren Umsetzung durch die konkrete Subklasse können diese Methoden nicht funktionieren.

20. **Was bedeutet `abstrakt` in diesem Zusammenhang?**  
    Eine abstrakte Methode hat nur eine Signatur, aber keinen Methodenkörper (keine Implementierung). Eine abstrakte Klasse darf solche unvollständigen Methoden enthalten, kann daher nicht direkt mit `new` instanziiert werden und zwingt konkrete Subklassen, diese Methoden zu implementieren.

21. **Welche Methode fehlt mindestens?**  
    `public int size()` (mit `@Override`).

---

## 11. Transfer: Interface oder abstrakte Klasse?

- **Mehrere Medientypen teilen gemeinsame Attribute und Verhalten:**  
  → **Eigene Superklasse** (oder eigene abstrakte Basisklasse), weil Felder/Zustand (`titel`, `inventarnummer`) und konkreter gemeinsamer Code vererbt werden sollen.
- **Eine eigene Sammlung soll sich wie eine Java-Liste verhalten:**  
  → **Abstrakte Bibliotheksklasse** (`AbstractList<T>` in Java / `Collection<T>` in C#), weil man so die meiste Listen-Funktionalität fertig erbt und nur minimale Methoden überschreiben muss.
- **Eine eigene Klasse soll mit einer `for-each`-Schleife durchlaufen werden können:**  
  → **Interface** (`Iterable<T>` in Java / `IEnumerable<T>` in C#), da dies eine reine Fähigkeit (Vertrag) ist, die jede beliebige Klasse zusätzlich zu ihrer eigenen Vererbungshierarchie annehmen kann.
- **Eine Klasse soll einen eigenen Mechanismus zum schrittweisen Durchlaufen von Elementen bereitstellen:**  
  → **Interface** (`Iterator<T>` in Java / `IEnumerator<T>` in C#), weil es exakt das Protokoll (`hasNext`/`next` bzw. `MoveNext`/`Current`) vorgibt, ohne eine Klassenhierarchie vorzuschreiben.

---

## Abschlussfragen

22. **Welche Vorteile bietet eine einfache Vererbungshierarchie bei späteren Erweiterungen?**  
    Weniger Code-Duplikation, einheitliche Schnittstelle (Polymorphie: z. B. alle Medien in einer `List<Medium>`), und neue Subklassen (wie `DVD`) lassen sich hinzufügen, ohne bestehende Klassen zu ändern.

23. **Was bewirken `extends` und `super(...)` (C#: `:` und `base(...)`)?**  
    - `extends` / `:` legt fest, dass eine Subklasse von einer Superklasse erbt und deren Attribute/Methoden übernimmt.
    - `super(...)` / `base(...)` ruft den Konstruktor (oder eine Methode) der Superklasse auf, damit deren private Attribute korrekt initialisiert werden.

24. **Welche Nachteile entstehen, wenn zu viele spezifische Eigenschaften in einer Superklasse landen?**  
    Die Superklasse wird unübersichtlich („Gott-Klasse“), und Subklassen erben Attribute/Methoden, die gar nicht zu ihnen passen (wie `Ausleihen()` beim `EBook`), was zu fehleranfälligem Code und Verletzung des Liskovschen Substitutionsprinzips führt.

25. **Was ist der Unterschied zwischen einer eigenen Superklasse und einer abstrakten Klasse aus der Java-Bibliothek?**  
    - Eine **eigene Superklasse** (z. B. `Medium`) modelliert die eigene Fachlogik/Domäne und ist meist konkret oder selbst gestaltet.
    - Eine **abstrakte Bibliotheksklasse** (z. B. `AbstractList` / `Collection<T>`) ist eine wiederverwendbare technische Infrastruktur aus der Standardbibliothek, die ein Standard-Interface bereits teilweise implementiert.

26. **Warum kann `AbstractList` nicht direkt instanziiert werden?**  
    Weil sie als `abstract` deklariert ist und unvollständige (`abstract`) Methoden wie `get()` und `size()` enthält. Ein direktes `new AbstractList()` hätte keinen ausführbaren Code für diese Methoden.

27. **Welche Methoden mussten Sie für Ihre `MedienListe` mindestens implementieren?**  
    In Java (`AbstractList<Medium>`): mindestens `get(int index)` und `size()`, sowie für sinnvolles Einfügen `add(int index, Medium element)` (bzw. `add(Medium)`).  
    In unserer C#-Lösung (`Collection<Medium>`): Konstruktor-Basisaufruf mit `List<Medium>`, Überschreibung von `InsertItem(...)` für `Add(...)`, plus `Get(int index)` und `Size()`.

28. **Warum kann eine neue Anforderung dazu führen, dass eine bestehende Hierarchie überarbeitet werden muss?**  
    Weil die ursprüngliche Annahme der Superklasse („jedes Medium ist physisch ausleihbar“) durch neue Typen (wie `EBook`) nicht mehr für alle Subklassen stimmt. Dann muss die Gemeinsamkeit aufgetrennt werden (z. B. in Zwischenklassen oder Interfaces).
