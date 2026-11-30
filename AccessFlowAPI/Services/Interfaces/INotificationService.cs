namespace AccessFlowAPI.Services.Interfaces
{
    public interface INotificationService
    {
        Task NotifyUserAsync(int userId, string type, string message, object? data = null);
        Task NotifyItGroupAsync(string type, string message, object? data = null);
    }
}