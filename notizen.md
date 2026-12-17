# mvvm

- Model - DB Model
- ViewModel - normale C# Klasse, via Binding werden Variablen mit XAML verbunden. Das VM ist dazu da, Eingaben zu validieren etc, für die Logik, stellt Methoden bereit!
- View - zeigt nur an

## Beispiel: Department

### Department.cs -> Model

Hier sind alle Attribute festgelegt und ein paar Methoden
Ist eine ganz normale C# Klasse, sie weiß nix von SQL. Erst EF Core (die Bibliothek für die DB-Anbindung) liest die Klasse. EF Core macht daraus die Tabelle Departments

### DepartmentsViewModel.cs

- Load Methode?

# Syntax

## Operatoren mit ?

`?` nach Attributen = darf null sein

`?.` = "Greif nur zu, wenn links nicht null ist, sonst ist das Ergebnis null", um sicher zu testen und zu verhindern, dass das Programm abstürzt

`??` = wie ein kurzes if. Wenn das Links davon true ist, nimm das, ansonsten giib das rechts zurück

## Klassen-Grundlagen

`using` (oben) -> quasi Import

Konstruktor - Klasse die einmal läuft, wenn eine neie Instanz erstellt wird.

`Irgend<Was>` -> Irgend mit etwas drin mit dem Typ von Was, nennt man Generics

`{ get; } = [];` -> `[]` ist der Startwert

- `internal`
- `sealed`
- `partial`

## Interface

= Ein Interface ist ein Vertrag (Contract), der festlegt, welche Methoden oder Eigenschaften eine Klasse bereitstellen muss.

Es sagt also:

- WAS eine Klasse können muss.
- Aber nicht WIE sie es macht.

Man benutzt ein Interface durch `:` nach dem Klassennamen.

## Dependency Injection

Wenn eine Klasse ein Objekt nicht selbst erstellt, sondern sagt, ich brauche in Objekt diesen Typs übergeben.
-> Z.B. `public DepartmentsViewModel(IDialogService dialogService)`
Es braucht ein Objekt mit dem Interface `IDialogService`. Was genau da rein kommt, ist egal.

## `[ObservableProperty]`

`[ObservableProperty]` vom CommunityToolkit.Mvvm erzeugt automatisch aus einem privaten Feld (z. B. `_isEmpty`) eine öffentliche Property (`IsEmpty`) mit get und set. Der generierte Setter prüft selbst, ob sich der Wert tatsächlich verändert, speichert ihn dann im Feld und ruft `OnPropertyChanged()` (aus `ObservableObject`) auf, das die `PropertyChanged`-Benachrichtigung auslöst. (Nicht `SetProperty()` – das steht so im generierten Code, geprüft mit Toolkit 8.4.2.) Dadurch weiß die View, dass sie sich aktualisieren muss.

Warum der Aufwand? Ohne `[ObservableProperty]` müsstest du diese ~10 Zeilen für jede Eigenschaft selbst schreiben. Und vergisst du einmal `OnPropertyChanged`, aktualisiert sich die UI nicht.

## ObservableCollection statt List

Können beides quasi das Selbe. Der unterschied ist, dass ObservableCollection enine Änderung meldet. Deshalb verwendet man in MVVM-Anwendungen häufig ObservableCollection für Daten, die direkt in der Oberfläche angezeigt werden.
Mit einer normalen List würde zwar die Liste wachsen, die Tabelle auf dem Bildschirm aber nicht.

- `IsEmpty` (ObservableProperty) → meldet, wenn der Wert ersetzt wird
- `Departments` (ObservableCollection) → meldet, wenn sich der Inhalt ändert

### Wieso hat z.B. Departments nur ein `get;` aber kein `set;`

`Load()` erstellt keine neue ObservableCollection, sondern:

1. `Clear()` – entfernt alle bisherigen Elemente.
2. `Add()` – fügt die neu geladenen Elemente hinzu.

Das Collection-Objekt selbst bleibt immer dasselbe. Dadurch kann die Oberfläche es weiterhin beobachten und bekommt über `CollectionChanged` mit, wenn sich der Inhalt verändert.

## Daten aus der DB verarbeiten

### `.ToDictionary(department => department.Id);`

LINQ-Methode in C#. Sie wandelt eine Sammlung (z. B. eine List) in ein Dictionary um.
Ein Dictionary speichert Daten als Key-Value-Paare (Schlüssel-Wert-Paare), also Hash.
In dem Fall Nach der Department ID.
etzt kannst du sehr schnell ein Department über seine ID finden

## Lambda

Eine Funktion ohne Namen. Statt eine komplette Methode anzulegen, nutzt du den Lambda-Operator `=>`

## `is int`

Patternmatching, also sozusagen, ist das links ein int?

## `RelayCommand`

ObservableProperty generiert Properties, RelayCommand generiert Commands

Eigentlich hat man immer eine Code behind Datei für jedes XAML. XAML kann nicht direkt Methoden aus
irgendwelchen Klassen aufrufen. Die Code Behind Datei wäre die View. Aber die View soll keine Logik enthalten. Binding ist dabei die Brücke zwischen XAML und ViewModel. Ein Binding zeigt aber immer nur auf eine Property, nicht eine Methode. Deshalb der Unweg mit den Commands.
Man könnte das ganze Zeug auch in die View packen, das passt aber nicht zu MVVM.
Die Commands werden durch RelayCommand vor einer Methode automatisch erzeugt. Sie hängen ein Command hinter den Methodennamem.

Wenn die View `CreateCommand` ausführt, wird automatisch deine Methode `Create()` aufgerufen.
Aus:

```csharp
[RelayCommand]
private void Create()
{
    // ...
}
```

wird...

```csharp
public IRelayCommand CreateCommand { get; }
```

## `nameof()`

`nameof()` ist ein eingebauter C#-Operator. Er liefert den Namen einer Variable, Property oder Methode als Text (String) zurück.

## Delegate

`EventHandler<bool>`

Das ist ein Event-Delegate mit einem bool Parameter.
Ein Delegate ist vereinfacht gesagt ein Typ, der festlegt, welche Methoden-Signatur zu ihm passt.

Ein `EventHandler<bool>` erwartet eine Methode mit zwei Parametern:

```csharp
void MeineMethode(object? sender, bool e) // Also ein sender und ein bool
{
    Console.WriteLine(e);
}
```

## Events schreiben

```csharp
public event EventHandler<bool>? CloseRequested;
```

Das ist eine Event-Deklaration in C#.
Damit erstellt ein ViewModel ein Event, auf das sich andere Klassen registrieren können.

So wird das Event ausgelöst vom ViewModel:

```csharp
CloseRequested?.Invoke(this, true);
```

So registrieren sich die Views:

```csharp
viewModel.CloseRequested += (_, saved) => DialogResult = saved;
```

Mit `+=` registriert sich die View für das CloseRequested event.
(Mit `-=` könnte man unsubscriben).
Das, was im Lambda steht, ist das, was gemacht wird, wenn das Event ausgelöst wurde.

`DialogResult = saved`: DialogResult ist eine Eigenschaft, die jedes WPF-Window hat. Wird es gesetzt (bool), mit egal ob true oder false, schließt es sich. Wurde es auf true ersetzt, gibt `ShowDialog()` true zurück, ansonten false.

Unser DialogService nutzt

```csharp
private static bool ShowDialog(Window window)
{
    window.Owner = Application.Current.MainWindow;
    return window.ShowDialog() == true;
}
```

Heißt also, der DialogService wartet, bis das Window beendet wurde.
Wurde das Window mit true beendet, dann wurde auf Speichern geklickt.
Dann wird `Load()` aufgerufen, um Entitäten aus der DB neu zu laden und in der Tabelle den Stand korrekt anzuzeigen.

### Warum nicht einfach `Close()`?

`Close()` würde das Fenster auch schließen. Aber dann gibt `ShowDialog()` immer false zurück, und das aufrufende ViewModel wüsste nicht, ob gespeichert wurde.

# Prinzipien

## `_` (Discard bei einem Lambda)

## CommunityToolkit

### Wofür?

.NET Bibliothek, die hilft, MVVM Pattern umzusetzen, ohne ständig wiedrholenden Code zu schreiben.

Dafür gibt es verschiedene Tools, wie Attribute wie `[RelayCommand]`.
Es liefert zusätzliche Informationen, die beispielsweise:

- Der Compiler auswerten kann.
- Ein Framework zur Laufzeit auslesen kann.
- Ein Source Generator während der Kompilierung verwenden kann.

### Wobei helfen die Attribute?

Das Grundproblem liegt darin, dass die View, wenn man Binding benutzt, einmal eine Variable
etc. auslesen beim rendern. Wenn sich der Wert dann ändert, kriegt die View das nicht mit. Sie fragt nie nach.

Deshalb gibt es in .NET ein Interface, `INotifyPropertyChanged`:

```csharp
public interface INotifyPropertyChanged
{
    event PropertyChangedEventHandler? PropertyChanged;
}
```

Es verlang nur „Wenn deine Klasse dieses Interface implementiert, muss sie ein Event namens PropertyChanged bereitstellen.“
Dieses Event dient dazu, anderen Klassen mitzuteilen, dass sich eine Property verändert hat.

Beispiel, wie eine Klasse das Interface implementieren könnte:

```csharp
public class DepartmentViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private bool _isEmpty;

    public bool IsEmpty
    {
        get => _isEmpty;
        set
        {
            _isEmpty = value;

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(IsEmpty))
            );
        }
    }
}
```

Ohne Toolkit:

```csharp
partial class DepartmentsViewModel // zweite Hälfte derselben Klasse
{
    public bool IsEmpty // aus _isEmpty wird IsEmpty
    {
        get => _isEmpty;
        set
        {
            if (!EqualityComparer<bool>.Default.Equals(_isEmpty, value)) // = "if (_isEmpty != value)"
            {
                OnIsEmptyChanging(value);       // Haken "gleich ändert sich was" (leer)
                OnPropertyChanging(...IsEmpty); // Vorab-Klingel
                _isEmpty = value;               // speichern
                OnIsEmptyChanged(value);        // Haken "hat sich geändert" (leer)
                OnPropertyChanged(...IsEmpty);  // die Klingel für die View
            }
        }
    }

    partial void OnIsEmptyChanging(bool value);             // leere Haken, die du füllen KANNST
    partial void OnIsEmptyChanged(bool value);
}
```

Mit Toolkit:

```csharp
internal sealed partial class DepartmentsViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isEmpty;
```

-> Erzeugt automatisch `public bool IsEmpty` + "Klingel"
-> Das funktioniert dadurch, dass Klassen, die das nutzen ein partial sind. Das Toolkit
erzeugt eine weitere Datei mit Klassen-partial und dem IsEmpty Attribut. Ohne partial erlaubt C# keine zweite Datei. Die Klasse muss außerdem von ObservableObject erben

### Tools

#### `: ObservableObject`

Basisklasse, von der man erben muss, um bestimmte Tools nutzen zu können.

#### `[ObservableProperty]`

- Generiert ein public Attribut zu einem privaten Attribut, vor dem es steht. Dafür muss die
  Klasse ein partial sein. Es wird ein weiteres partial der Klasse generiert mit dem Public Attribut.
  Außerdem benachricht die Property die View bei Änderungen.

#### `[NotifyPropertyChangedFor(nameof(X))]`

Um eine Änderung einer Property zu melden.

Beispiel:

```csharp
[ObservableProperty]
[NotifyPropertyChangedFor(nameof(CanSave))]
private string _name = "";

public bool CanSave => !string.IsNullOrWhiteSpace(Name);
```

„Wenn sich Name ändert, benachrichtige die View auch über CanSave.“

#### `[RelayCommand]`

Aus einer Methode wird ein Command. Das Toolkit generiert aus einer Methode einen Command,
den man quasi durch Binding wie eine normale Property einbinden kann.

Wieso ist das einfacher?

#### `[RelayCommand(CanExecute = nameof(CanSave))]`

CanExecute entscheidet, ob ein Command ausgeführt werden darf.

#### `[NotifyCanExecuteChangedFor(nameof(SaveCommand))]`

Beispiel:

```csharp
[ObservableProperty]
[NotifyCanExecuteChangedFor(nameof(SaveCommand))]
private string _name = "";
```

„Wenn sich Name ändert, soll SaveCommand seine Ausführbarkeit neu prüfen.“
Das Toolkit löst dafür intern `CanExecuteChanged` aus.

Merke: NotifyCanExecuteChangedFor aktualisiert die Frage: Darf dieser Button jetzt ausgeführt werden?

## Ein Fenster modal öffnen

= Ein Fenster öffnet sich über den aktuellen Inhalt und blockiert die Bedienung dahinter, in der Regel bis man es schließt

## Oberserver Pattern

Design Pattern aus der objektorientierten Programmierung.

Alltags-Beispiel: YouTube-Kanal

- Leute abonnieren einen Kanal
- Sobald ein neues Video erscheint, werden alle Abonennten benachrichtigt
  -> Niemand muss selbst ständig prüfen, ob es was neues gibt

Dafür hat man ein Subject (Observable), das man mit einer `subscribe()`-Methode abonnieren kann. Dieses verwaltet die Observerliste und benachrichtigt bei einer Änderungen. Observer kriegen dann per `notify()` eine Benachrichtigung, wenn sie vorher beim Subjekt registriert haben.

## DialogService

Funktioniert quasi durch ein Observer-Pattern.

ViewModels sollen unabhängig von Views sein. Deshalb nutzen wir ein Observer-Pattern.

Der DialogService ist ein Vermittler zwischen ViewModel und View.
Statt dass ViewModels selbst eine View öffnen, kriegen sie einen DialogService.

„Der DialogService wird in der View erzeugt und ans ViewModel übergeben. Er kann zwei Dinge: eine Ja/Nein-Abfrage zeigen (Confirm) und ein Bearbeiten-Fenster öffnen (ShowEditor, überladen für Abteilung und Mitarbeiter). Beides ist modal: Der Code wartet, bis das Fenster zu ist, und gibt dann zurück, ob bestätigt bzw. gespeichert wurde.“

Der DialogService hat folgende Methoden:

- `Confirm` => Methode, um das "Wirklich Löschen" abzufragen mit MessageBox
- `ShowEditor` (Department)
- `ShowEditor` (Employee)
- Außerdem: `ShowDialog` (Hilfsmethode)

Beispiel:

```csharp
if (_dialogService.ShowEditor(viewModel))
{
    Load();
}
```

Subject ist beispielsweise EditViewModel. Dieses meldet das Event "CloserRequest"

## Wie werden View und ViewModel verbunden?

Wo sucht View zur passenden Property, wenn es ein Binding gibt?

Dafür setzt die code-behind-Datei einen DataContext.

## Wie werden Views aufgerufen?

Oben in der Main Window Datei wird das Kürzel "views" für den Namespace festgelegt, in dem alle Views liegen:

```xml
xmlns:views="clr-namespace:OrgTree.App.Views"
```

Dann wird beim Laden `InitializeComponent()` aufgerufen.
Dabei wird MainWindow.xaml von oben bis unten gelesen und für jedes Tag ein Objekt erstellt, indem die Klassen jeweils initialisiert werden:

```
<TabControl>          → new TabControl()
<TabItem>             → new TabItem()
<views:EmployeesView/> → new EmployeesView()   ← hier!
<TextBlock>           → new TextBlock()
```

# Tabellen (Employees, Departments)

## Welche Komponente wird dafür verwendet?

Wir bentutzen DataGrid und ItemSource.
Außerdem setzen wir einen DataContext. Das ist das zugehörige ViewModel.

DataGrid = Tabellenkomponente von WPF
ItemSource = Sagt, dass das die Daten sind, die benutzt werden (Eigenschaft vom DataGrid):

```xml
<DataGrid ItemsSource="{Binding Departments}"
          AutoGenerateColumns="False"
          IsReadOnly="True">
```

Wir setzen AutoGenerated auf false. Mit autogenerated true würden das DataGrid für jede öffentliche Property eine Spalte bauen mit Property nAMEN Als Überschrift.
Stattdessen setzen wir die Columns selber.

`isReadOnly="True"`: Die Benutzer können die Tabellenwerte nicht direkt bearbeiten.

Zwischen

```xml
<DataGrid.Columns>
...
</DataGrid.Columns>
```

definiert man alle Spalten der Tabelle. Wir benutzen unterschiedliche Spaltenarten:

1. DataGridTextColumn

```xml
<DataGridTextColumn Header="Id" Binding="{Binding Id}"/>
```

=> Überschrift Name, Binding auf Name des Department-Objekts

2. DataGridTemplateColumn

Diese Spalten sind flexibler. Du kannst selbst bestimmen, was darin angezeigt wird. Du verwendest sie beispielsweise für die Farbe und für die Aktionen.

```xml
<DataGridTemplateColumn CellTemplate="{StaticResource RowActionsTemplate}"/>
```

=> CellTemplate bestimmt, was in jeder Zelle dieser Spalte angezeigt wird. `{StaticResource RowActionsTemplate}` holt eine bereits definierte Vorlage namens RowActionsTemplate, das ist woanders definiert, in App.xaml.

## Wie sind Delete und Edit aufgebaut?

Im Code:

```xml
<DataTemplate x:Key="RowActionsTemplate">
    <StackPanel Orientation="Horizontal">
        <Button Style="{StaticResource IconButton}" // verwendet IconButton Styling wieder
                Content="&#xE74D;" // Unicode zeichen
                ToolTip="Löschen" // Beim Hovern
                AutomationProperties.AutomationId="DeleteButton" // Gibt dem Button ne Id
                AutomationProperties.Name="Löschen" // Accessible Name (für Screenreader)
                Command="{Binding DataContext.DeleteCommand, RelativeSource={RelativeSource AncestorType=DataGrid}}" // Command ist die WPF-Eigenschaft, bestimmt, welche Aktion ausgeführt wird. RelativeResource heißt: Suche ein übergeordnetes Element vom Typ DataGrid.
                Wir brauchen das, weil der Button in einer Tabellenzeile liegt und der DataContext darüber liegt. Der Button sucht standardmäßig in seinem eigenen DataContext. Aber dort liegt nicht der DeleteCommand, den wir brauchen. Er liegt im ViewModel darüber.
                CommandParameter="{Binding}"/> // Command Parameter definiert, was Command bekommt, wenn man ihn ausführt. Inhalt: Nur Binding, also ohne beispielsweise nen Propertynamen, nehmen wir das ganze Objekt (also zum beispiel ein ganzes Department).
    </StackPanel>
</DataTemplate>
```

Der Command sagt, WAS passieren soll, und der Parameter sagt, MIT WELCHEN DATEN es passieren soll.

## DataTrigger

Beispiel:

```xml
<DataTemplate.Triggers>
    <DataTrigger Binding="{Binding ColorHex}" Value="{x:Null}">
        <Setter TargetName="Swatch"
                Property="Visibility"
                Value="Collapsed"/>

        <Setter TargetName="Empty"
                Property="Visibility"
                Value="Visible"/>
    </DataTrigger>
</DataTemplate.Triggers>
```

DataTrigger

## Was ist eine Solution und was ein Projekt?

Eine Solution ist eine Projektmappe. Also sozusagen der übergeordnete Container, der mehrere, zusammengehörige Projekte bündelt.

Ein Projekt (.csproj) ist immer Teil einer Solution.
Jedes Projekt wird separat kompiliert, entweder zu einer ausführbaren Dtei (.exe), oder zu einer .dll,
Dynamic Link Library, also quasi einer Code-Library.

## xUnit

Testframework, das wir benutzen für C#.

`[Fact]`: ein Test, ein Fall.

## FlaUI

Framework für automatisierte Benutzeroberflächentests unter Windows.
Also kann man so das Frontend testen, wie wenn es ein echter Mensch machen würde.

Nutzt Microsofrt UI Automation.
Das ist eine Schnittstelle, die in Windows eingebaut ist.
Sie ist eigentlich für Barrierefreieheit gedacht, also für Screenreader.
Dafür muss die App Elementen ids geben, damit man diese im Test ansprechen kann.

## Framework vs. Library

## Arrange Act Assert

## DB-Migrationen

## Was sind Static Resources?

gegenstück?

## `x:Key="..."`

# Unsere Datenbank

## SQLite, wie geht das

SQLite ist eine Datenbank, die du direkt in deine Anwendung integrieren kannst. Die ganze DB ist eine einzige Datei (orgtree.db, festgelegt in OrgTreeContext).

SQLite st sehr leichtgewichtig und schnell, einfach weiterzugeben (nur eine Datei) und Open-Source.

## EF Core (Entity Framework Core)

EF Core ist ein Objekt-Relational Mapper (ORM)

Es ist eine Technik in der Softwareentwicklung, mit der Objekte aus einer objektorientierten Programmiersprache auf Tabellen einer relationalen Datenbank abgebildet werden.

Heißt also, anstatt SQL schreiben zu müssen, kann man einfach direkt mit C#-Klassen arbeiten.
EF Core übersetzt deinen C#-Code in SQL und führt die Abfrage aus.

Beispiel:

`SELECT * FROM Kunden;` => `var kunden = dbContext.Kunden.ToList();`

### Wie übersetzt EF Core C# in SQL?

Durch den Change Tracker!

Er merkt sich beim Laden von Entitäten aus der DB den ursprünglichen Zustand derer.
Wenn man die Entität jetzt verändert, weiß EF Core, was wir verändert haben, indem es vergleicht.

Erst wenn man dann `SaveChanges()` aufruft, dann vergleicht EF Core die beobachteten Objekte mit ihrem vorherigen Zustand. Es erstellt so automatisch SQL und führt es aus.

- Eine neue Entität erstellen => `INSERT`
- Eine Entität verändern => `UPDATE`
- Eine Entität löschen => `DELETE`

### DBContext

Der DBContext ist die wichtigste Komponente von EF Core.
Seine 4 Aufgaben sind:

1. Verbindung zur Datenbank herstellen.
2. Daten aus der Datenbank laden.
3. Änderungen an Daten beobachten (Change Tracker).
4. Änderungen mit `SaveChanges()` in der Datenbank speichern.

Das erste, was man machen muss, ist also einen DbContext erstellen. Man erstellt dafür eine neue Klasse und erbt mit `:` nach dem Klassennamen von DbContext.

Dann erstellt man DbSets, hier ein Set der Klasse Kunde:

```csharp
public DbSet<Employee> Employees => Set<Employee>();
```

Außerdem muss man festlegen, wo die DB-File abgelegt wird:

```csharp
public static string DatabasePath { get; set; } = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "OrgTree",
    "orgtree.db");
```

`OnConfiguring`: Legt fest, wie EF Core die Datenbank erreicht.
`OnModelCreating`: Legt fest, wie deine Daten und Beziehungen aufgebaut sind.

### DataContext nutzen

```csharp
using var db = new OrgTreeContext();
```

Das kommt sehr oft vor. Es erzeugt eine neue Instanz der Datenbankklasse.
Damit wird die Verbindung zur SQLite-DB vorbereitet.

Die Instanz `db` wird dann für DB-Aktionen genutzt.
EF Core erzeugt eine DB Verbindung, wenn man wirklich an die DB geht (z.B. `SaveChanges()`).

#### `using`

Das using ist extrem wichtig.
Es sagt: "Ruf auf db automatisch `Dispose()` auf, sobald die Variable ihren Gültigkeitsbereich verlässt, also wenn der Block an sein Ende läuft, in der die Variable exisiert, und auch dann, wenn vorher eine Exception fliegt"

`Dispose()` räumt beim OrgTreeContext unter anderem Folgendes auf:

1. Datenbankverbindung: Die SQLite-Verbindung wird geschlossen bzw. zurückgegeben. Gerade bei SQLite ist das relevant, weil die .db-Datei sonst gesperrt bleiben kann. Das bemerkst du z. B. in Tests, wenn du die Datei löschen willst.
2. Change Tracker: Alle geladenen und verfolgten Entitäten (Employee, Department) werden losgelassen, damit der Speicher frei werden kann.
3. Interne Dienste des Kontexts werden freigegeben.

=> Ruft also `Dispose()` zum Aufräumen und Freigeben auf, wenn ein Blockende erreicht wird/ return / break, Exception passiert.

#### Was würde passieren ohne `using`?

Normalerweise öffent und shcließt EF Core die DB-Verbindung nach jeder Abfrage.
Falls aber irgendwie was passiert, ne Exception passiert oder so, dann lkann es sein, dass die DB-Verbindung offen bleibt und die .db Datei gesperrt bleibt und warten oder fehlschlagen.

Ohne using verlässt du dich darauf, dass alles zufällig gut geht und der GC irgendwann aufräumt. Mit using ist garantiert, dass sofort und an einer festen Stelle aufgeräumt wird, auch bei Fehlern.

## Migrationen

Eine Migration ist im Grunde eine Art Änderungsprotokoll für deine Datenbankstruktur.
Wenn du beispielsweise deiner Klasse Employee eine neue Eigenschaft hinzufügst, muss auch die SQLite-Datenbank entsprechend angepasst werden. Genau dafür sind Migrationen da.

Eine Migration ist ein versioniertes Änderungsskript für das Datenbankschema.

Wenn man also Changes macht, muss man:

- C# Klasse verändern
- Migration erstellen
- DB Aktualisieren

SQL-Befehl: `UPDATE`

Manchmal programmiert man Up und Down Methoden, dann kann man eine Migration zurückrollen.

### Wann laufen Migrationen?

Migrationen laufen jedes Mal, wenn die App startet.
Bei einer Neuinstallation sind die Zwischenschritte eigentlich unnötig.

Aber arbeitet man mit anderen Entwicklern zusammen, dann sind Migrationen nötig.
Man will ja nicht immer eine komplett neue DB haben udn alle Daten verlieren...

# Fragen

- Was ist Core was ist App
- Was ist Property was Attribut
- Wie funktioniert das alles mit der DB
