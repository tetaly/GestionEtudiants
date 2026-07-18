using Microsoft.Maui.Controls.Shapes;

namespace GestionEtudiants;

public sealed class RootFlyoutPage : FlyoutPage
{
    private readonly HomePage _home;
    private readonly MainPage _form;
    private readonly ListeEtudiantsPage _list;
    public MainPage FormPage => _form;
    public ListeEtudiantsPage ListPage => _list;

    public RootFlyoutPage(HomePage home, MainPage form, ListeEtudiantsPage list)
    {
        _home = home; _form = form; _list = list;
        FlyoutLayoutBehavior = FlyoutLayoutBehavior.Popover;
        Flyout = CreerMenu();
        Afficher(_home, "Accueil");
    }

    private ContentPage CreerMenu()
    {
        var accueil = CreerBouton("Accueil", () => Afficher(_home, "Accueil"));
        var ajouter = CreerBouton("Ajouter un étudiant", () => Afficher(_form, "Ajouter un étudiant"));
        var liste = CreerBouton("Liste des étudiants", () => Afficher(_list, "Liste des étudiants"));
        return new ContentPage
        {
            Title = "Menu",
            BackgroundColor = Color.FromArgb("#F8FAFC"),
            Content = new Grid
            {
                RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto) },
                Children =
                {
                    new Border
                    {
                        BackgroundColor = Color.FromArgb("#111827"), StrokeThickness = 0, Padding = new Thickness(24, 42, 24, 26),
                        Content = new VerticalStackLayout
                        {
                            Spacing = 8,
                            Children =
                            {
                                new Border { HeightRequest = 54, WidthRequest = 54, HorizontalOptions = LayoutOptions.Start, BackgroundColor = Color.FromArgb("#4F46E5"), StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 17 }, Content = new Label { Text = "CF", TextColor = Colors.White, FontSize = 18, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center } },
                                new Label { Text = "CampusFlow", TextColor = Colors.White, FontSize = 23, FontAttributes = FontAttributes.Bold, Margin = new Thickness(0, 7, 0, 0) },
                                new Label { Text = "Gestion des étudiants", TextColor = Color.FromArgb("#94A3B8"), FontSize = 13 }
                            }
                        }
                    },
                    new VerticalStackLayout { Spacing = 7, Padding = new Thickness(14, 24), Children = { accueil, ajouter, liste } }.Assign(Grid.RowProperty, 1),
                    new Label { Text = "Mini-projet MAUI • 2026", TextColor = Color.FromArgb("#94A3B8"), FontSize = 11, HorizontalTextAlignment = TextAlignment.Center, Margin = new Thickness(15, 18) }.Assign(Grid.RowProperty, 2)
                }
            }
        };
    }

    private static Border CreerBouton(string texte, Action action)
    {
        var item = new Border
        {
            BackgroundColor = Colors.Transparent, StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 14 },
            Padding = new Thickness(16, 15), HorizontalOptions = LayoutOptions.Fill,
            Content = new Grid
            {
                ColumnDefinitions = { new ColumnDefinition(4), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
                Children =
                {
                    new BoxView { BackgroundColor = Color.FromArgb("#4F46E5"), CornerRadius = 2, WidthRequest = 4, HeightRequest = 20, VerticalOptions = LayoutOptions.Center },
                    new Label { Text = texte, TextColor = Color.FromArgb("#1E293B"), FontSize = 15, FontAttributes = FontAttributes.Bold, VerticalTextAlignment = TextAlignment.Center, Margin = new Thickness(13, 0, 0, 0) }.Assign(Grid.ColumnProperty, 1),
                    new Label { Text = "›", TextColor = Color.FromArgb("#94A3B8"), FontSize = 22, VerticalTextAlignment = TextAlignment.Center }.Assign(Grid.ColumnProperty, 2)
                }
            }
        };
        var tap = new TapGestureRecognizer(); tap.Tapped += (_, _) => action(); item.GestureRecognizers.Add(tap); return item;
    }

    public void Afficher(Page page, string titre)
    {
        page.Title = titre;
        Detail = new NavigationPage(page) { BarBackgroundColor = Color.FromArgb("#111827"), BarTextColor = Colors.White };
        IsPresented = false;
    }

    public static RootFlyoutPage? Current => Application.Current?.Windows.FirstOrDefault()?.Page as RootFlyoutPage;
}

internal static class ElementExtensions
{
    public static T Assign<T>(this T element, BindableProperty property, object value) where T : BindableObject { element.SetValue(property, value); return element; }
}
