# OrgTree – Lernguide für die Präsentation

Meine Wiederholungsunterlage: Wie funktioniert das Projekt, besonders die Tabellen und die
Datenbankanbindung – und wie erkläre ich das, wenn ich gefragt werde.

---

## Fortschritt

| # | Thema | Status |
|---|-------|--------|
| 0 | Das große Bild (Architektur, Projekte, Begriffe) | angelegt |
| 1 | C#-Grundlagen, die im Projekt vorkommen | offen |
| 2 | Datenbank: Entitäten (`Employee`, `Department`) | offen |
| 3 | Datenbank: `OrgTreeContext` & EF Core | offen |
| 4 | Datenbank: Migrationen & App-Start | offen |
| 5 | WPF & XAML: Wie eine Oberfläche beschrieben wird | offen |
| 6 | MVVM & Data Binding | offen |
| 7 | Tabellen: Mitarbeiter (`EmployeesView` ↔ `EmployeesViewModel`) | offen |
| 8 | Tabellen: Abteilungen (`DepartmentsView` ↔ `DepartmentsViewModel`) | offen |
| 9 | Anlegen/Bearbeiten/Löschen (Edit-Fenster, Validierung) | offen |
| 10 | Tests | offen |

Die Reihenfolge ist ein Vorschlag – wir springen dahin, wo ich anfangen will.

---

## 0 · Das große Bild

### Was ist das Projekt?

Eine HR-Desktop-App: Mitarbeiter und Abteilungen verwalten, Hierarchie und Organigramm anzeigen.
Läuft nur unter Windows (WPF).

### Aufbau

```
src/
├─ OrgTree.Core/   Daten & Logik:  Employee, Department, OrgTreeContext (Datenbank)
└─ OrgTree.App/    Oberfläche:     XAML-Views, ViewModels, Dialoge
tests/             automatische Tests für beides
```

- **App kennt Core, Core kennt App nicht.** Core hat kein WPF → die Logik ist ohne Oberfläche testbar.
- **Datenbank:** SQLite (eine einzelne Datei, kein Server) über **Entity Framework Core** (EF Core).
- **UI-Muster:** MVVM mit der Bibliothek CommunityToolkit.Mvvm.

### Die wichtigsten Begriffe (Kurzfassung – Details in den Kapiteln)

| Begriff | In einem Satz |
|---------|---------------|
| **WPF** | Microsofts Framework für Windows-Desktop-Oberflächen. |
| **XAML** | XML-artige Sprache, in der die Oberfläche beschrieben wird (wie HTML für WPF). |
| **MVVM** | Trennung in Model (Daten), View (XAML) und ViewModel (Logik/Zustand für die View). |
| **EF Core** | ORM: übersetzt C#-Objekte in Tabellenzeilen und LINQ in SQL. |
| **DbContext** | Die C#-Klasse, die „die Datenbank“ darstellt (`OrgTreeContext`). |
| **Migration** | Versionierter Bauplan, der das DB-Schema aus den C#-Klassen erzeugt/ändert. |

*(wird in den Kapiteln ausgebaut)*

---

## 1 · C#-Grundlagen, die im Projekt vorkommen

*offen*

## 2 · Datenbank: Entitäten

*offen*

## 3 · Datenbank: `OrgTreeContext` & EF Core

*offen*

## 4 · Datenbank: Migrationen & App-Start

*offen*

## 5 · WPF & XAML

*offen*

## 6 · MVVM & Data Binding

*offen*

## 7 · Tabellen: Mitarbeiter

*offen*

## 8 · Tabellen: Abteilungen

*offen*

## 9 · Anlegen, Bearbeiten, Löschen

*offen*

## 10 · Tests

*offen*

---

## Mögliche Prüfungsfragen – Sammlung

*(wird pro Kapitel gefüllt: Frage → kurze Antwort, die ich so sagen kann)*

---

## Glossar

*(Begriffe alphabetisch, wächst mit)*
