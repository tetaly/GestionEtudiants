using GestionEtudiants.Services;
using Microsoft.Extensions.Logging;
#if ANDROID
using Android.Content.Res;
using Microsoft.Maui.Handlers;
#endif

namespace GestionEtudiants;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
#if ANDROID
        // Supprime les soulignements Material natifs pour obtenir de vrais champs modernes.
        EntryHandler.Mapper.AppendToMapping("ModernEntry", (handler, view) =>
            handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(Android.Graphics.Color.Transparent));
        PickerHandler.Mapper.AppendToMapping("ModernPicker", (handler, view) =>
            handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(Android.Graphics.Color.Transparent));
        DatePickerHandler.Mapper.AppendToMapping("ModernDatePicker", (handler, view) =>
            handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(Android.Graphics.Color.Transparent));
#endif
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        });
        builder.Services.AddSingleton<EtudiantDatabase>();
#if ANDROID
        builder.Services.AddSingleton<INotificationScheduler, Platforms.Android.AndroidNotificationScheduler>();
#else
        builder.Services.AddSingleton<INotificationScheduler, NullNotificationScheduler>();
#endif
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddSingleton<ListeEtudiantsPage>();
        builder.Services.AddSingleton<RootFlyoutPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
