using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using GestionEtudiants.Models;
using GestionEtudiants.Services;

namespace GestionEtudiants;

public partial class MainPage : ContentPage
{
    private readonly EtudiantDatabase _database;
    private readonly ObservableCollection<Etudiant> _etudiants = [];
    private Etudiant? _selection;
    private string _photoPath = string.Empty;

    public MainPage(EtudiantDatabase database)
    {
        InitializeComponent(); _database = database;
        AgePicker.ItemsSource = Enumerable.Range(18, 13).ToList();
        EtudiantsView.ItemsSource = _etudiants; ConvocationDatePicker.Date = DateTime.Today.AddDays(1);
    }
    protected override async void OnAppearing() { base.OnAppearing(); await ChargerAsync(); }
    private async Task ChargerAsync()
    {
        var ids = _etudiants.Where(e => e.EstSelectionne).Select(e => e.Matricule).ToHashSet(); _etudiants.Clear();
        foreach (var e in await _database.GetAllAsync()) { e.EstSelectionne = ids.Contains(e.Matricule); _etudiants.Add(e); }
        CountLabel.Text = $"Étudiants ({_etudiants.Count})";
    }
    private bool TryLireFormulaire(out Etudiant e)
    {
        e = new(); var nom = NomEntry.Text?.Trim() ?? ""; var prenom = PrenomEntry.Text?.Trim() ?? ""; var email = EmailEntry.Text?.Trim() ?? "";
        const string lettres = @"^[A-Za-zÀ-ÖØ-öø-ÿ]+(?:[ '-][A-Za-zÀ-ÖØ-öø-ÿ]+)*$";
        if (!Regex.IsMatch(nom, lettres) || !Regex.IsMatch(prenom, lettres)) { Erreur("Le nom et le prénom doivent contenir uniquement des lettres."); return false; }
        if (AgePicker.SelectedItem is not int age) { Erreur("Veuillez choisir un âge entre 18 et 30 ans."); return false; }
        var sexe = HommeRadio.IsChecked ? "Homme" : FemmeRadio.IsChecked ? "Femme" : "";
        if (sexe.Length == 0) { Erreur("Veuillez choisir le sexe."); return false; }
        if (!Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$")) { Erreur("Veuillez saisir une adresse e-mail valide."); return false; }
        e = new() { Nom = nom.ToUpperInvariant(), Prenom = prenom, Email = email, Age = age, Sexe = sexe, Photo = _photoPath }; return true;
    }
    private async void Erreur(string message) => await DisplayAlertAsync("Validation", message, "OK");
    private async void OnAjouterClicked(object sender, EventArgs args)
    {
        if (!TryLireFormulaire(out var e)) return;
        await _database.SaveAsync(e);
        await ChargerAsync();
        Vider();
        await DisplayAlertAsync("Ajout réussi", "L’étudiant a été ajouté avec succès.", "OK");
    }
    private async void OnModifierClicked(object sender, EventArgs args)
    {
        if (_selection is null) { Erreur("Sélectionnez un étudiant dans la liste."); return; }
        if (!TryLireFormulaire(out var e)) return;
        e.Matricule = _selection.Matricule;
        await _database.SaveAsync(e);
        await ChargerAsync();
        Vider();
        await DisplayAlertAsync("Modification réussie", "Les informations de l’étudiant ont été mises à jour.", "OK");
    }
    private async void OnSupprimerClicked(object sender, EventArgs args)
    {
        if (_selection is null) { Erreur("Sélectionnez un étudiant dans la liste."); return; }
        if (!await DisplayAlertAsync("Confirmation", $"Supprimer {_selection.Nom} {_selection.Prenom} ?", "Oui", "Non")) return;
        await _database.DeleteAsync(_selection);
        await ChargerAsync();
        Vider();
        await DisplayAlertAsync("Suppression réussie", "L’étudiant a été supprimé avec succès.", "OK");
    }
    private void OnEtudiantSelectionChanged(object sender, SelectionChangedEventArgs args)
    {
        _selection = args.CurrentSelection.FirstOrDefault() as Etudiant; if (_selection is null) return;
        ChargerChamps(_selection);
    }

    public void ChargerPourModification(Etudiant etudiant)
    {
        _selection = etudiant;
        ChargerChamps(etudiant);
    }

    private void ChargerChamps(Etudiant etudiant)
    {
        FormTitle.Text = $"Modifier l’étudiant N° {etudiant.Matricule}";
        NomEntry.Text = etudiant.Nom;
        PrenomEntry.Text = etudiant.Prenom;
        EmailEntry.Text = etudiant.Email;
        AgePicker.SelectedItem = etudiant.Age;
        HommeRadio.IsChecked = etudiant.Sexe == "Homme";
        FemmeRadio.IsChecked = etudiant.Sexe == "Femme";
        _photoPath = etudiant.Photo;
        PhotoImage.Source = string.IsNullOrWhiteSpace(_photoPath) ? null : ImageSource.FromFile(_photoPath);
    }
    private async void OnChoisirPhotoClicked(object sender, EventArgs args)
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Choisir une photo", FileTypes = FilePickerFileType.Images }); if (result is null) return;
        var ext = Path.GetExtension(result.FileName).ToLowerInvariant(); if (ext is not ".jpg" and not ".jpeg" and not ".png") { Erreur("Seules les images JPG et PNG sont acceptées."); return; }
        var destination = Path.Combine(FileSystem.AppDataDirectory, $"{Guid.NewGuid():N}{ext}"); await using var source = await result.OpenReadAsync(); await using var target = File.Create(destination); await source.CopyToAsync(target);
        _photoPath = destination; PhotoImage.Source = ImageSource.FromFile(destination);
    }
    private async void OnConvoquerClicked(object sender, EventArgs args)
    {
        var emails = _etudiants.Where(e => e.EstSelectionne).Select(e => e.Email).Distinct().ToList(); if (emails.Count == 0) { Erreur("Cochez au moins un étudiant."); return; }
        var date = ConvocationDatePicker.Date ?? DateTime.Today; if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) { Erreur("La convocation ne peut pas avoir lieu un samedi ou un dimanche."); return; }
        var corps = $"Cher(e) étudiant(e),\n\nVous êtes invité(e) à vous présenter à l’administration le {date:dd/MM/yyyy} à 9h00.\n\nBien à vous.";
        try { var message = new EmailMessage { Subject = "Convocation à l’administration", Body = corps }; foreach (var adresse in emails) message.To.Add(adresse); await Email.Default.ComposeAsync(message); }
        catch (FeatureNotSupportedException) { Erreur("Aucune application d’e-mail compatible n’est disponible."); }
        catch (Exception ex) { Erreur($"Impossible d’ouvrir l’application d’e-mail : {ex.Message}"); }
    }
    private void Vider()
    {
        _selection = null; EtudiantsView.SelectedItem = null; FormTitle.Text = "Nouvel étudiant"; NomEntry.Text = PrenomEntry.Text = EmailEntry.Text = string.Empty;
        AgePicker.SelectedIndex = -1; HommeRadio.IsChecked = FemmeRadio.IsChecked = false; _photoPath = string.Empty; PhotoImage.Source = null;
    }
}
