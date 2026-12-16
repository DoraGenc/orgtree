using CommunityToolkit.Mvvm.ComponentModel;

namespace OrgTree.App.ViewModels;

// Elternklasse
internal abstract class EditViewModel : ObservableObject
{
    // Konstruktor
    protected EditViewModel(int? id)
    {
        Id = id;
    }

    public event EventHandler<bool>? CloseRequested;

    // GET für id
    public int? Id { get; }
    
    // Flag, ob Id übergeben
    public bool HasId => Id != null;

    // Heading anpassen; Wenn Id da: Editieren, sonst Erstellen
    public string Heading => HasId ? "Editieren" : "Erstellen";

    public string DisplayName { get; protected set; } = "";

    protected void RequestClose(bool saved)
    {
        CloseRequested?.Invoke(this, saved);
    }
}
