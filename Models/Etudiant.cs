using System.ComponentModel;
using System.Runtime.CompilerServices;
using SQLite;

namespace GestionEtudiants.Models;

[Table("Etudiants")]
public class Etudiant : INotifyPropertyChanged
{
    private bool _estSelectionne;
    [PrimaryKey, AutoIncrement] public int Matricule { get; set; }
    [NotNull] public string Nom { get; set; } = string.Empty;
    [NotNull] public string Prenom { get; set; } = string.Empty;
    public int Age { get; set; }
    [NotNull] public string Sexe { get; set; } = string.Empty;
    public string Photo { get; set; } = string.Empty;
    [NotNull] public string Email { get; set; } = string.Empty;
    [Ignore] public bool EstSelectionne { get => _estSelectionne; set { if (_estSelectionne == value) return; _estSelectionne = value; OnPropertyChanged(); } }
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
