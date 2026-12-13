# mvvm

- Model - DB Model
- ViewModel - normale C# Klasse, via Binding werden Variablen mit XAML verbunden. Das VM ist dazu da, Eingaben zu validieren etc, für die Logik, stellt Methoden bereit!
- View - zeigt nur an

## Beispiel: Department

### Department.cs -> Model

Hier sind alle Attribute festgelegt und ein paar Methoden
Ist eine ganz normale C# Klasse, sie weiß nix von SQL. Erst EF Core (die Bibliothek für die DB-Anbindung) liest die Klasse. EF Core macht daraus die Tabelle Departments

### DepartmentsViewModel.cs

- TodICTIONARY
- Load Methode?
- RelayCommand?
- CommunityToolkit

# Syntax

## Operatoren mit ?

? nach Attributen = darf null sein

?. = "Greif nur zu, wenn links nicht null ist, sonst ist das Ergebnis null", um sicher zu testen und zu verhindern, dass das Programm abstürzt

?? = wie ein kurzes if. Wenn das Links davon true ist, nimm das, ansonsten giib das rechts zurück

## Klassen-Grundlagen

using (oben) -> quasi Import

Konstruktor - Klasse die einmal läuft, wenn eine neie Instanz erstellt wird.

Irgend<Was> -> Irgend mit etwas drin mit dem Typ von Was, nennt man Generics

{ get; } = []; -> [] ist der Startwert

- internal
- sealed
- partial

## Interface

= Ein Interface ist ein Vertrag (Contract), der festlegt, welche Methoden oder Eigenschaften eine Klasse bereitstellen muss.

Es sagt also:

- WAS eine Klasse können muss.
- Aber nicht WIE sie es macht.

Man benutzt ein Interface durch : nach dem Klassennamen.

## Dependency Injection

Wenn eine Klasse ein Objekt nicht selbst erstellt, sondern sagt, ich brauche in Objekt diesen Typs übergeben.
-> Z.B. public DepartmentsViewModel(IDialogService dialogService)
Es braucht ein Objekt mit dem Interface IDialogService. Was genau da rein kommt, ist egal.

## [ObservableProperty]

[ObservableProperty] vom CommunityToolkit.Mvvm erzeugt automatisch aus einem privaten Feld (z. B. \_isEmpty) eine öffentliche Property (IsEmpty) mit get und set. Der generierte Setter prüft selbst, ob sich der Wert tatsächlich verändert, speichert ihn dann im Feld und ruft OnPropertyChanged() (aus ObservableObject) auf, das die PropertyChanged-Benachrichtigung auslöst. (Nicht SetProperty() – das steht so im generierten Code, geprüft mit Toolkit 8.4.2.) Dadurch weiß die View, dass sie sich aktualisieren muss.

Warum der Aufwand? Ohne [ObservableProperty] müsstest du diese ~10 Zeilen für jede Eigenschaft selbst schreiben. Und vergisst du einmal OnPropertyChanged, aktualisiert sich die UI nicht.

## ObservableCollection statt List

Können beides quasi das Selbe. Der unterschied ist, dass ObservableCollection enine Änderung meldet. Deshalb verwendet man in MVVM-Anwendungen häufig ObservableCollection für Daten, die direkt in der Oberfläche angezeigt werden.
Mit einer normalen List würde zwar die Liste wachsen, die Tabelle auf dem Bildschirm aber nicht.

- IsEmpty (ObservableProperty) → meldet, wenn der Wert ersetzt wird
- Departments (ObservableCollection) → meldet, wenn sich der Inhalt ändert

### Wieso hat z.B. Departments nur ein get; aber kein set;

Load() erstellt keine neue ObservableCollection, sondern:

1. Clear() – entfernt alle bisherigen Elemente.
2. Add() – fügt die neu geladenen Elemente hinzu.
   Das Collection-Objekt selbst bleibt immer dasselbe. Dadurch kann die Oberfläche es weiterhin beobachten und bekommt über CollectionChanged mit, wenn sich der Inhalt verändert.

## Daten aus der DB verarbeiten

## .ToDictionary(department => department.Id);

LINQ-Methode in C#. Sie wandelt eine Sammlung (z. B. eine List) in ein Dictionary um.
Ein Dictionary speichert Daten als Key-Value-Paare (Schlüssel-Wert-Paare), also Hash.
In dem Fall Nach der Department ID.
etzt kannst du sehr schnell ein Department über seine ID finden

## Lambda

Eine Funktion ohne Namen. Statt eine komplette Methode anzulegen, nutzt du den Lambda-Operator =>

## is int

Patternmatching, also sozusagen, ist das links ein int?

## RelayCommand

ObservableProperty generiert Properties, RelayCommand generiert Commands

Eigentlich hat man immer eine Code behind Datei für jedes XAML. XAML kann nicht direkt Methoden aus
irgendwelchen Klassen aufrufen. Die Code Behind Datei wäre die View. Aber die View soll keine Logik enthalten. Binding ist dabei die Brücke zwischen XAML und ViewModel. Ein Binding zeigt aber immer nur auf eine Property, nicht eine Methode. Deshalb der Unweg mit den Commands.
Man könnte das ganze Zeug auch in die View packen, das passt aber nicht zu MVVM.
Die Commands werden durch RelayCommand vor einer Methode automatisch erzeugt. Sie hängen ein Command hinter den Methodennamem.

Wenn die View CreateCommand ausführt, wird automatisch deine Methode Create() aufgerufen.
Aus:

[RelayCommand]
private void Create()
{
    // ...
}

wird...

public IRelayCommand CreateCommand { get; }


## nameof()

nameof() ist ein eingebauter C#-Operator. Er liefert den Namen einer Variable, Property oder Methode als Text (String) zurück.




## EF Core






# Prinzipien

## dialogService

Die View ruft das ViewModel auf und übergibt einen DialogService.

IDialogService ist ein Interface. Es sagt

## CommunityToolkit

### Wofür?

.NET Bibliothek, die hilft, MVVM Pattern umzusetzen, ohne ständig wiedrholenden Code zu schreiben.

Dafür gibt es verschiedene Tools, wie Attribute wie [RelayCommand].
Es liefert zusätzliche Informationen, die beispielsweise:
- Der Compiler auswerten kann.
- Ein Framework zur Laufzeit auslesen kann.
- Ein Source Generator während der Kompilierung verwenden kann.

Wobei helfen die Attribute?

Das Grundproblem liegt darin, dass die View, wenn man Binding benutzt, einmal eine Variable
etc. auslesen beim rendern. Wenn sich der Wert dann ändert, kriegt die View das nicht mit. Sie fragt nie nach. 

Deshalb gibt es in .NET ein Interface, INotifyPropertyChanged:

public interface INotifyPropertyChanged
{
    event PropertyChangedEventHandler? PropertyChanged;
}

Es verlang nur „Wenn deine Klasse dieses Interface implementiert, muss sie ein Event namens PropertyChanged bereitstellen.“
Dieses Event dient dazu, anderen Klassen mitzuteilen, dass sich eine Property verändert hat.

Beispiel, wie eine Klasse das Interface implementieren könnte:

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


Ohne Toolkit:

partial class DepartmentsViewModel                          // zweite Hälfte derselben Klasse
{
    public bool IsEmpty                                     // aus _isEmpty wird IsEmpty
    {
        get => _isEmpty;
        set
        {
            if (!EqualityComparer<bool>.Default.Equals(_isEmpty, value))   // = "if (_isEmpty != value)"
            {
                OnIsEmptyChanging(value);                   // Haken "gleich ändert sich was" (leer)
                OnPropertyChanging(...IsEmpty);             // Vorab-Klingel
                _isEmpty = value;                           // speichern
                OnIsEmptyChanged(value);                    // Haken "hat sich geändert" (leer)
                OnPropertyChanged(...IsEmpty);              // die Klingel für die View
            }
        }
    }

    partial void OnIsEmptyChanging(bool value);             // leere Haken, die du füllen KANNST
    partial void OnIsEmptyChanged(bool value);
}


Mit Toolkit:

internal sealed partial class DepartmentsViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isEmpty;

-> Erzeugt automatisch public bool IsEmpty + "Klingel"
-> Das funktioniert dadurch, dass Klassen, die das nutzen ein partial sind. Das Toolkit
erzeugt eine weitere Datei mit Klassen-partial und dem IsEmpty Attribut. Ohne partial erlaubt C# keine zweite Datei. Die Klasse muss außerdem von ObservableObject erben

### Tools

#### : ObservableObject
Basisklasse, von der man erben muss, um bestimmte Tools nutzen zu können.

#### [ObservableProperty]
- Generiert ein public Attribut zu einem privaten Attribut, vor dem es steht. Dafür muss die
Klasse ein partial sein. Es wird ein weiteres partial der Klasse generiert mit dem Public Attribut.
Außerdem benachricht die Property die View bei Änderungen.

#### [NotifyPropertyChangedFor(nameof(X))]

Um eine Änderung einer Property zu melden.

Beispiel:

[ObservableProperty]
[NotifyPropertyChangedFor(nameof(CanSave))]
private string _name = "";

public bool CanSave => !string.IsNullOrWhiteSpace(Name);

„Wenn sich Name ändert, benachrichtige die View auch über CanSave.“


#### [RelayCommand]
Aus einer Methode wird ein Command. Das Toolkit generiert aus einer Methode einen Command,
den man quasi durch Binding wie eine normale Property einbinden kann.

Wieso ist das einfacher?


#### [RelayCommand(CanExecute = nameof(CanSave))]
CanExecute entscheidet, ob ein Command ausgeführt werden darf.


#### [NotifyCanExecuteChangedFor(nameof(SaveCommand))]

Beispiel:

[ObservableProperty]
[NotifyCanExecuteChangedFor(nameof(SaveCommand))]
private string _name = "";

„Wenn sich Name ändert, soll SaveCommand seine Ausführbarkeit neu prüfen.“
Das Toolkit löst dafür intern CanExecuteChanged aus.

Merke: NotifyCanExecuteChangedFor aktualisiert die Frage: Darf dieser Button jetzt ausgeführt werden?

# Fragen

- Was ist Core was ist App
- das toolkit erzeugt noch mehr für die klasse? wie?
- Was ist Property was Attribut
