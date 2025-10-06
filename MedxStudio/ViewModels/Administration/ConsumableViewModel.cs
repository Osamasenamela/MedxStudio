namespace MedxStudio.ViewModels.Administration
{
    public class ConsumableViewModel
    {
        public int ConsumableID { get; set; }
        public string ItemName { get; set; }
        public string ItemType { get; set; }
        public string Unit { get; set; }
        public int ReorderLevel { get; set; }
        public int CurrentStock { get; set; }
        public decimal UnitCost { get; set; }
        public bool NeedsReorder => CurrentStock <= ReorderLevel;
    }
}
