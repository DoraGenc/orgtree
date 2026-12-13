# OrgTree – Lernmodus für die Präsentation

## Worum es gerade geht

Dora präsentiert dieses Projekt in Kürze und bekommt dabei **tiefe technische Fragen** gestellt
(z. B. „Wie ist die Datenbank angebunden?“). Der Code wurde größtenteils mit AI erstellt; Dora
kann SQL/Datenbanken, aber **C#, WPF, XAML, MVVM und Entity Framework Core sind ihr fremd**.

Ziel: Sie soll jeden relevanten Teil selbst erklären können – Ablauf, Syntax und das _Warum_.
Schwerpunkt ist die **Tabellenlogik** (Mitarbeiter-/Abteilungstabellen in der UI) und die
**Datenbankanbindung**.

## Wie wir arbeiten

- Gilt immer: Skills `teach-me` und `easy-explain`.
- Antworten auf Deutsch, Code und Bezeichner bleiben Englisch.
- **Nur verifizierte Aussagen.** Vor jeder Behauptung den echten Code lesen; bei Verhalten von
  EF Core/WPF/CommunityToolkit lieber nachsehen als raten. Was nicht geprüft ist, als ungeprüft markieren.
- Immer am **echten Code** erklären: klickbarer Link `[Datei.cs:42](src/...#L42)` + Ausschnitt.
- Fremde Konzepte an Bekanntes anknüpfen (SQL, allgemeine Programmierung).
- Fällt beim Durchgehen ein Bug oder eine Schwäche auf: benennen (das kann in der Präsentation
  gefragt werden), **nicht stillschweigend fixen**. Code nur ändern, wenn Dora es sagt.
- Dora sagt, womit wir anfangen und wann es weitergeht.

## Lern-Dokument

`docs/lernguide.md` ist Doras Wiederholungsunterlage. Nach jedem abgeschlossenen Thema dort
festhalten:

- menschenverständlich, konkret, präzise – so, dass sie es ohne den Chat wieder versteht
- echte Code-Ausschnitte mit Dateipfad + Zeile
- Syntax-Erklärungen („was bedeutet `=>` hier“) als kurze Tabellen/Listen
- pro Thema ein Block **„Mögliche Prüfungsfragen“** mit kurzer, sagbarer Antwort
- Begriffe ins Glossar am Ende
- Bestehende Abschnitte aktualisieren statt duplizieren; Abschnitt „Fortschritt“ pflegen

## Projekt in einem Satz (verifiziert)

WPF-Desktop-App (.NET 10) mit MVVM (CommunityToolkit.Mvvm). `src/OrgTree.App` = UI (XAML, Views,
ViewModels), `src/OrgTree.Core` = Entitäten + `OrgTreeContext` (EF Core, SQLite). Abhängigkeit nur
App → Core. Die DB wird beim Start in `App.xaml.cs` per `db.Database.Migrate()` erstellt/aktualisiert.
