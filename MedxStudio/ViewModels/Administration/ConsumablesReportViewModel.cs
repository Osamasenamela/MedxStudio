namespace MedxStudio.ViewModels.Administration
{
    public class ConsumablesReportViewModel
    {
        public DateTime GeneratedDate { get; set; }
        public int TotalItems { get; set; }
        public int LowStockItems { get; set; }
        public decimal TotalValue { get; set; }
        public List<ConsumableReportItem> Consumables { get; set; } = new();
    }
}
