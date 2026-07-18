namespace GestionEtudiants;
public partial class App : Application
{
    private readonly RootFlyoutPage _root;
    public App(RootFlyoutPage root) { InitializeComponent(); _root = root; }
    protected override Window CreateWindow(IActivationState? activationState) => new(_root);
}
