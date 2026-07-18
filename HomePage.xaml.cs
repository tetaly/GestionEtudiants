using GestionEtudiants.Services;

namespace GestionEtudiants;

public partial class HomePage : ContentPage
{
    private readonly EtudiantDatabase _database;
    private readonly INotificationScheduler _notifications;
    public HomePage(EtudiantDatabase database, INotificationScheduler notifications)
    {
        InitializeComponent(); _database = database; _notifications = notifications;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _notifications.PlanifierRappelHebdomadaireAsync();
        var items = await _database.GetAllAsync();
        TotalLabel.Text = items.Count.ToString();
        AverageLabel.Text = items.Count == 0 ? "0" : items.Average(e => e.Age).ToString("F1");
    }
    private void OnAddStudentClicked(object? sender, EventArgs e) => RootFlyoutPage.Current?.Afficher(RootFlyoutPage.Current.FormPage, "Ajouter un étudiant");
    private void OnListClicked(object? sender, EventArgs e) => RootFlyoutPage.Current?.Afficher(RootFlyoutPage.Current.ListPage, "Liste des étudiants");
}
