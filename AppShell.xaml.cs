namespace GestionEtudiants;

public partial class AppShell : Shell
{
    public AppShell(HomePage homePage, MainPage studentsPage, ListeEtudiantsPage listPage)
    {
        InitializeComponent();

        Items.Add(new FlyoutItem
        {
            Title = "Accueil",
            Route = "accueil",
            Items = { new ShellContent { Title = "Accueil", Route = "accueil-page", ContentTemplate = new DataTemplate(() => homePage) } }
        });
        Items.Add(new FlyoutItem
        {
            Title = "Ajouter un étudiant",
            Route = "ajouter",
            Items = { new ShellContent { Title = "Ajouter un étudiant", Route = "ajouter-page", ContentTemplate = new DataTemplate(() => studentsPage) } }
        });
        Items.Add(new FlyoutItem
        {
            Title = "Liste des étudiants",
            Route = "liste",
            Items = { new ShellContent { Title = "Liste des étudiants", Route = "liste-page", ContentTemplate = new DataTemplate(() => listPage) } }
        });
        Items.Add(new FlyoutItem
        {
            Title = "À propos",
            Route = "apropos",
            Items = { new ShellContent { Title = "À propos", Route = "apropos-page", ContentTemplate = new DataTemplate(CreerPageAPropos) } }
        });
    }

    private static ContentPage CreerPageAPropos() => new()
    {
        Title = "À propos",
        BackgroundColor = Color.FromArgb("#F3F6FB"),
        Content = new VerticalStackLayout
        {
            Padding = new Thickness(28, 55), Spacing = 14,
            Children =
            {
                new Label { Text = "🎓", FontSize = 54, HorizontalTextAlignment = TextAlignment.Center },
                new Label { Text = "CampusFlow", FontSize = 28, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#172554"), HorizontalTextAlignment = TextAlignment.Center },
                new Label { Text = "Application mobile de gestion des étudiants", FontSize = 15, TextColor = Color.FromArgb("#64748B"), HorizontalTextAlignment = TextAlignment.Center },
                new Label { Text = "Développée avec .NET MAUI et SQLite", FontSize = 13, TextColor = Color.FromArgb("#94A3B8"), HorizontalTextAlignment = TextAlignment.Center }
            }
        }
    };
}
