namespace MedxStudio.Services.Interfaces
{
    
    
        public interface INotificationService
        {
            Task SendUrgentAlertAsync(string message, List<int> userIds);
            Task SendMedicationReminderAsync(int prescriptionId);
            Task SendLowStockAlertAsync(int consumableId);
        }
    
}
