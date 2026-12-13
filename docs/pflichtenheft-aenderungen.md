# Pflichtenheft – Änderungen

Grundsatz: Text an den Code anpassen. Ausnahme: /L160/ (Löschbestätigung) und /F240/ (Organigramm aufklappen) bleiben Muss und werden noch programmiert.

## Glossar – neu

| Begriff | Erklärung |
|---|---|
| Hex-Farbcode | Farbangabe mit # und 3, 6 oder 8 Zeichen aus 0–9/A–F, z. B. #55AAFF |
| Migration | Versionierte Änderung am Datenbankaufbau, wird beim Start automatisch angewendet |
| MVVM | Entwurfsmuster, das Oberfläche (View), Anzeigelogik (ViewModel) und Daten (Model) trennt |

## Kap. 1.2

„Validierung und Duplikatsprüfung von Eingaben“ → „Formatprüfung der Telefonnummer und Duplikatsprüfung für Abteilungsnamen“

## Kap. 2.3.1

„des System“ → „des Systems“

## Kap. 3.1 – neue Zeile

> Bibliothek: CommunityToolkit.Mvvm (MVVM-Muster)

## Kap. 4.1.1

- **/F110/** → Über eine Navigationsleiste am oberen Rand kann jederzeit zwischen den Bereichen gewechselt werden. Über das Logo links gelangt der Nutzer zurück zum Startdialog
- **/F120/** → Die Bereiche in der Navigationsleiste sind ‘Abteilungen’, ‘MitarbeiterInnen’, ‘Baumansicht’ und ‘Organigramm’. Der Startdialog führt in dieselben Bereiche
- **/F130/** → Erstellen, Bearbeiten und Löschen befinden sich in der Listenansicht der Bereiche ‘Abteilungen’ und ‘MitarbeiterInnen’. Bearbeiten ist zusätzlich in der Baumansicht möglich (/F270/)

## Kap. 4.1.2

- **/F140/** → Mitarbeiterprofile können angelegt, bearbeitet und gelöscht werden. Gespeichert werden Vorname, Nachname, Telefonnummer, Abteilung und die Kennzeichnung als Abteilungsleitung (/D100/). Ohne Vor- oder Nachname kann nicht gespeichert werden

## Kap. 4.1.3

- **/F170/** → Abteilungen können angelegt, bearbeitet und gelöscht werden. Gespeichert werden Bezeichnung, Leitung, übergeordnete Abteilung und Farbe (/D110/). Ohne Bezeichnung kann nicht gespeichert werden
- **/F250/ neu** → Jeder Abteilung kann eine Farbe als Hex-Farbcode zugewiesen werden. Ungültige Eingaben werden mit Hinweis abgelehnt, gültige in einer Vorschau gezeigt. Die Farbe erscheint im Organigramm und in der Baumansicht, Standard ist Hellgrau (#EEEEEE)

## Kap. 4.1.4

- **/F200/** → Die Baumansicht zeigt die Hierarchie links in einem geteilten Fenster. Abteilungen sind aufklappbare Ordner mit ihren Mitarbeitern und Unterabteilungen. Abteilungsleiter stehen oben und sind hervorgehoben
- **/F210/** → Bei Auswahl eines Mitarbeiters werden rechts seine Daten (/D100/) angezeigt, inklusive Kennzeichnung als Abteilungsleitung
- **/F260/ neu** → Mitarbeiter ohne Abteilung stehen im Ordner ‘Ohne Abteilung’
- **/F270/ neu** → Bei Auswahl einer Abteilung werden rechts ihre Daten (/D110/) angezeigt. Mitarbeiter und Abteilungen können dort direkt bearbeitet und gespeichert werden. Die Auswahl bleibt nach dem Speichern erhalten

## Kap. 4.1.5

- **/F220/ anhängen:** Dargestellt werden Abteilungen, die eine übergeordnete oder mindestens eine untergeordnete Abteilung haben

## Kap. 4.1.6 Datenkonsistenz – neu

- **/F280/** Eine Abteilung hat höchstens eine Leitung, ein Mitarbeiter leitet höchstens eine Abteilung. Bei neuer Leitung verliert die bisherige ihre Kennzeichnung
- **/F290/** Wer als Leitung gesetzt wird, wird automatisch der Abteilung zugeordnet
- **/F300/** Die Abteilung selbst und ihre Unterabteilungen können nicht als übergeordnete Abteilung gewählt werden (keine Kreise)
- **/F310/** Wird eine Abteilung gelöscht, werden ihre Unterabteilungen zu obersten Abteilungen und ihre Mitarbeiter haben keine Abteilung mehr
- **/F320/** Wird ein Abteilungsleiter gelöscht, hat die Abteilung keine Leitung mehr

## Kap. 4.2

- Überschrift 4.2.1 → „Listenansichten“
- **/F110W/** → Prüfung des Formats der Telefonnummer
- **/F130W/** streichen (steht jetzt in /F170/)
- **/F170W/** streichen (ist jetzt /F250/)

## Kap. 5

- **/D100/:** Abteilung → *Optional*; neu: Kennzeichnung als Abteilungsleitung (Optional, nur mit Abteilung)
- **/D110/:** neu: Farbe (Optional, Hex-Farbcode)

## Kap. 7.1 – dritten Absatz ersetzen

> Ist ein Bereich noch leer, zeigt die Anwendung einen Hinweis, wie man den ersten Eintrag anlegt. Solange Pflichtfelder leer sind, ist Speichern deaktiviert. Ungültige Eingaben werden direkt am Feld gemeldet. Vor dem Löschen fragt die Anwendung nach einer Bestätigung.

## Kap. 8

- Benutzbarkeit: „die wichtigste Funktionen“ → „die wichtigsten Funktionen“
- Zuverlässigkeit → … Fehlerhafte Eingaben werden abgefangen, **um** inkonsistente Daten zu vermeiden (siehe 4.1.6)
- Wartbarkeit → Der Code ist aufgeteilt in OrgTree.Core (Daten, Datenbankzugriff) und OrgTree.App (Oberfläche, MVVM-Muster). Dadurch sind Fehler leichter zu finden und Änderungen einfacher

## Kap. 9 – neu nummeriert

**9.1 Mitarbeiterverwaltung**
- /T100/ Mitarbeiter mit allen Daten anlegen (/F140/)
- /T110/ Mitarbeiter ändern und speichern (/F140/)
- /T120/ Mitarbeiter steht korrekt in der Liste (/F150/)
- /T130/ Zweiten Mitarbeiter anlegen, Liste per Klick auf Spaltenkopf sortieren (/F160/)
- /T140/ Ohne Vorname ist Speichern deaktiviert (/F140/)
- /T150/ Mitarbeiter löschen, vorher Bestätigung (/F140/, /L160/)

**9.2 Abteilungsverwaltung**
- /T160/ Abteilung mit Bezeichnung, Leitung, übergeordneter Abteilung und Farbe anlegen (/F170/, /F250/)
- /T170/ Abteilung ändern und speichern (/F170/)
- /T180/ Abteilung steht korrekt in der Liste (/F180/)
- /T190/ Zweite Abteilung anlegen, Liste sortieren (/F190/)
- /T200/ Farbe „blau“ eingeben → Hinweis, Speichern deaktiviert (/F250/)
- /T210/ Eigene Unterabteilungen werden nicht als übergeordnete Abteilung angeboten (/F300/)
- /T220/ Abteilung mit Mitarbeitern und Unterabteilung löschen, vorher Bestätigung. Mitarbeiter unter ‘Ohne Abteilung’, Unterabteilung ist oberste Abteilung (/F310/, /L160/)

**9.3 Organisationsstruktur**
- /T230/ Baumansicht zeigt Hierarchie korrekt (/F200/)
- /T240/ Abteilungsleiter auswählen → Daten und Kennzeichnung korrekt (/F210/)
- /T250/ Abteilung im Baum umbenennen → sofort sichtbar (/F270/)
- /T260/ Mitarbeiter ohne Abteilung steht unter ‘Ohne Abteilung’ (/F260/)
- /T270/ Organigramm zeigt Hierarchie korrekt (/F220/)
- /T280/ Felder zeigen richtige Bezeichnung, Leitung und Farbe (/F230/, /F250/)
- /T290/ Feld zu- und aufklappen, zugeklappt ist die Leitung nicht sichtbar (/F240/)

**9.4 Fehlermeldungen**
- /T300/ Buchstaben in Telefonnummer → Fehlermeldung, nicht gespeichert (/F110W/)
- /T310/ Doppelter Abteilungsname → Fehlermeldung, nicht gespeichert (/F140W/)

**9.5 Navigation**
- /T320/ Startdialog führt in alle vier Bereiche (/F100/, /F120/)
- /T330/ Navigationsleiste wechselt zwischen allen Bereichen, Logo führt zum Start (/F110/)

## Kap. 10 – zweiten Absatz ersetzen

> Entwicklungswerkzeug ist Visual Studio Code mit der Erweiterung C# Dev Kit, Voraussetzung ist das .NET SDK 10. Die SDK-Version ist über global.json festgelegt, dotnet-ef über dotnet-tools.json. Für Unit-Tests gibt es das xUnit-Projekt OrgTree.Core.Tests.

## Kap. 11

„…wird es bei Bedarf im Installationsprozess erstellt.“ → „…legt die Anwendung es beim ersten Start automatisch an. Die Datenbank wird beim Start ebenfalls automatisch angelegt bzw. aktualisiert (Migration).“

## Zum Schluss

- Inhaltsverzeichnis aktualisieren (4.1.6, 4.2.1)
- Hex-Farbcode, Migration und MVVM im Text blau markieren

## Noch zu programmieren

1. Löschbestätigung in `Delete` von EmployeesViewModel und DepartmentsViewModel (/L160/)
2. Auf-/Zuklappen im Organigramm (/F240/)
3. Optional: Telefonnummer-Prüfung (/F110W/) und Duplikatsprüfung (/F140W/), sonst schlagen /T300/ und /T310/ fehl
