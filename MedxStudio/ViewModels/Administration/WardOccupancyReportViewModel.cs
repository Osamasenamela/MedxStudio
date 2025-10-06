using MedxStudio.Models.DTO;

namespace MedxStudio.ViewModels.Administration
{
    public class WardOccupancyReportViewModel
    {
        public DateTime GeneratedDate { get; set; }
        public int TotalWards { get; set; }
        public int TotalCapacity { get; set; }
        public int TotalOccupied { get; set; }
        public decimal OverallOccupancyRate { get; set; }
        public List<WardOccupancyDto> WardData { get; set; } = new();
    }
}
