namespace GestionEtudiants.Services;
public interface INotificationScheduler { Task PlanifierRappelHebdomadaireAsync(); }
public sealed class NullNotificationScheduler : INotificationScheduler { public Task PlanifierRappelHebdomadaireAsync() => Task.CompletedTask; }
