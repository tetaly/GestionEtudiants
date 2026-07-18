using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using GestionEtudiants.Models;
using GestionEtudiants.Services;
using SQLite;

namespace GestionEtudiants.Platforms.Android;

public sealed class AndroidNotificationScheduler : INotificationScheduler
{
    public async Task PlanifierRappelHebdomadaireAsync()
    {
        var activity = Platform.CurrentActivity;
        if (activity is null) return;
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
            await Permissions.RequestAsync<Permissions.PostNotifications>();

        var intent = new Intent(activity, typeof(WeeklyStudentReceiver));
        var flags = PendingIntentFlags.UpdateCurrent;
        if (OperatingSystem.IsAndroidVersionAtLeast(23)) flags |= PendingIntentFlags.Immutable;
        var pending = PendingIntent.GetBroadcast(activity, 1001, intent, flags);
        var alarm = (AlarmManager?)activity.GetSystemService(Context.AlarmService);
        var prochain = ProchainLundiDixHeures();
        if (pending is not null) alarm?.SetInexactRepeating(AlarmType.RtcWakeup, prochain.ToUnixTimeMilliseconds(), AlarmManager.IntervalDay * 7, pending);
    }

    private static DateTimeOffset ProchainLundiDixHeures()
    {
        var maintenant = DateTime.Now;
        var jours = ((int)DayOfWeek.Monday - (int)maintenant.DayOfWeek + 7) % 7;
        var date = maintenant.Date.AddDays(jours).AddHours(10);
        if (date <= maintenant) date = date.AddDays(7);
        return new DateTimeOffset(date);
    }
}

[BroadcastReceiver(Enabled = true, Exported = false)]
public sealed class WeeklyStudentReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null) return;
        const string channelId = "etudiants_hebdomadaire";
        var manager = (NotificationManager?)context.GetSystemService(Context.NotificationService);
        if (OperatingSystem.IsAndroidVersionAtLeast(26))
            manager?.CreateNotificationChannel(new NotificationChannel(channelId, "Résumé des étudiants", NotificationImportance.Default));

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "etudiants.db3");
        var etudiants = File.Exists(dbPath) ? new SQLiteConnection(dbPath).Table<Etudiant>().ToList() : [];
        var moyenne = etudiants.Count == 0 ? 0 : etudiants.Average(e => e.Age);
        var texte = $"{etudiants.Count} étudiant(s) — moyenne d’âge : {moyenne:F1} ans";
        var notification = new NotificationCompat.Builder(context, channelId)
            .SetSmallIcon(Resource.Mipmap.appicon)
            .SetContentTitle("Gestion des étudiants")
            .SetContentText(texte).SetAutoCancel(true).Build();
        manager?.Notify(1002, notification);
    }
}
