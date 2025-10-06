namespace MedxStudio.Models.DTO
{
    public class WardOccupancyDto
    {
        public int WardID { get; set; }
        public string WardName { get; set; }
        public int Capacity { get; set; }
        public int CurrentOccupancy { get; set; }
        public int AvailableBeds { get; set; }
        public decimal OccupancyRate { get; set; }
    }
}
