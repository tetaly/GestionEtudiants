using System.Collections.ObjectModel;
using GestionEtudiants.Models;
using GestionEtudiants.Services;

namespace GestionEtudiants;

public partial class ListeEtudiantsPage : ContentPage
{
    private readonly EtudiantDatabase _database;
    private readonly ObservableCollection<Etudiant> _items = [];
    private List<Etudiant> _all = [];

    public ListeEtudiantsPage(EtudiantDatabase database)
    {
        InitializeComponent(); _database = database; StudentsList.ItemsSource = _items;
        ConvocationDate.Date = DateTime.Today.AddDays(1);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing(); _all = await _database.GetAllAsync(); Afficher(_all);
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue?.Trim() ?? "";
        Afficher(string.IsNullOrEmpty(query) ? _all : _all.Where(x =>
            x.Nom.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            x.Prenom.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            x.Matricule.ToString().Contains(query)).ToList());
    }

    private void Afficher(IEnumerable<Etudiant> source)
    {
        _items.Clear(); foreach (var item in source) _items.Add(item);
        SummaryLabel.Text = $"{_items.Count} étudiant{(_items.Count > 1 ? "s" : "")} • Touchez une fiche pour la modifier";
    }

    private void OnAddClicked(object? sender, EventArgs e)
    {
        var root = RootFlyoutPage.Current;
        if (root is not null) root.Afficher(root.FormPage, "Ajouter un étudiant");
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: Etudiant etudiant }) return;
        var confirme = await DisplayAlertAsync(
            "Supprimer l’étudiant",
            $"Voulez-vous vraiment supprimer {etudiant.Nom} {etudiant.Prenom} ?",
            "Supprimer", "Annuler");
        if (!confirme) return;

        await _database.DeleteAsync(etudiant);
        _all.RemoveAll(x => x.Matricule == etudiant.Matricule);
        Afficher(_all);
        await DisplayAlertAsync("Suppression réussie", "L’étudiant a été supprimé avec succès.", "OK");
    }

    private void OnStudentSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Etudiant etudiant) return;
        StudentsList.SelectedItem = null;
        var root = RootFlyoutPage.Current;
        if (root is null) return;
        root.FormPage.ChargerPourModification(etudiant);
        root.Afficher(root.FormPage, "Modifier un étudiant");
    }

    private async void OnInviteClicked(object? sender, EventArgs e)
    {
        var destinataires = _items.Where(x => x.EstSelectionne)
            .Select(x => x.Email).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
        if (destinataires.Count == 0)
        {
            await DisplayAlertAsync("Aucune sélection", "Cochez au moins un étudiant à convoquer.", "OK");
            return;
        }

        var date = ConvocationDate.Date ?? DateTime.Today;
        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            await DisplayAlertAsync("Date invalide", "La convocation ne peut pas avoir lieu un samedi ou un dimanche.", "OK");
            return;
        }

        var corps = $"Cher(e) étudiant(e),\n\nVous êtes invité(e) à vous présenter à l’administration le {date:dd/MM/yyyy} à 9h00.\n\nBien à vous.";
        var message = new EmailMessage { Subject = "Convocation à l’administration", Body = corps };
        foreach (var adresse in destinataires) message.To.Add(adresse);
        try
        {
            await Email.Default.ComposeAsync(message);
        }
        catch (FeatureNotSupportedException)
        {
            await DisplayAlertAsync("E-mail indisponible", "Aucune application d’e-mail n’est configurée sur ce téléphone.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erreur", $"Impossible d’ouvrir l’application d’e-mail : {ex.Message}", "OK");
        }
    }
}
