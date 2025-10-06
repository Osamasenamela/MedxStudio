namespace MedxStudio.ViewModels.Administration
{
    public class ConsumableReportItem
    {
        public string ItemName { get; set; }
        public string ItemType { get; set; }
        public int CurrentStock { get; set; }
        public int ReorderLevel { get; set; }
        public string Unit { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalValue { get; set; }
        public string Status { get; set; }
    }
}
