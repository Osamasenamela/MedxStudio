namespace MedxStudio.ViewModels.Mobile
{
    // Patient App ViewModels
    public class PatientProfileViewModel
    {
        public int PatientId { get; set; }
        public string PatientNumber { get; set; } = "";
        public string FullName { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public string BloodType { get; set; } = "";
        public string EmergencyContactName { get; set; } = "";
        public string EmergencyContactPhone { get; set; } = "";
    }

    public class AppointmentViewModel
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = "";
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "";
        public string Notes { get; set; } = "";
    }

    public class BookAppointmentRequest
    {
        public int DoctorId { get; set; }
        public DateTime PreferredDate { get; set; }
        public string PreferredTime { get; set; } = "";
        public string Reason { get; set; } = "";
        public string Notes { get; set; } = "";
    }

    public class PrescriptionViewModel
    {
        public int Id { get; set; }
        public string MedicationName { get; set; } = "";
        public string Dosage { get; set; } = "";
        public string Frequency { get; set; } = "";
        public string Duration { get; set; } = "";
        public string Instructions { get; set; } = "";
        public DateTime PrescribedDate { get; set; }
        public string PrescribedBy { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public class VitalSignsViewModel
    {
        public int Id { get; set; }
        public decimal? Temperature { get; set; }
        public string BloodPressure { get; set; } = "";
        public int? HeartRate { get; set; }
        public int? RespiratoryRate { get; set; }
        public decimal? OxygenSaturation { get; set; }
        public DateTime RecordedAt { get; set; }
        public string RecordedBy { get; set; } = "";
    }

    // Doctor App ViewModels
    public class DoctorDashboardMobileViewModel
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = "";
        public List<AppointmentViewModel> TodayAppointments { get; set; } = new();
        public List<CommunicationViewModel> PendingCommunications { get; set; } = new();
        public List<PatientSummaryViewModel> RecentPatients { get; set; } = new();
        public List<VisitViewModel> UpcomingVisits { get; set; } = new();
    }

    public class PatientSummaryViewModel
    {
        public int PatientId { get; set; }
        public string PatientNumber { get; set; } = "";
        public string FullName { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public DateTime? LastVisit { get; set; }
        public string Status { get; set; } = "";
        public string WardName { get; set; } = "";
        public string BedNumber { get; set; } = "";
    }

    public class CommunicationViewModel
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Message { get; set; } = "";
        public string Priority { get; set; } = "";
        public DateTime SentAt { get; set; }
        public string Status { get; set; } = "";
    }

    public class VisitViewModel
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = "";
        public DateTime ScheduledDate { get; set; }
        public string VisitType { get; set; } = "";
        public string Notes { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public class PrescribeMedicationRequest
    {
        public int PatientId { get; set; }
        public int MedicationId { get; set; }
        public string Dosage { get; set; } = "";
        public string Frequency { get; set; } = "";
        public string Duration { get; set; } = "";
        public string Instructions { get; set; } = "";
    }

    // Medical Aid Integration ViewModels
    public class EligibilityCheckRequest
    {
        public int PatientId { get; set; }
        public string SchemeCode { get; set; } = "";
        public string MembershipNumber { get; set; } = "";
        public string DependantCode { get; set; } = "";
    }

    // Medication Inventory ViewModels
    public class MedicationOrderRequest
    {
        public int ClinicId { get; set; }
        public int WholesalerId { get; set; }
        public List<OrderItemViewModel> Items { get; set; } = new();
        public string DeliveryAddress { get; set; } = "";
        public string Notes { get; set; } = "";
    }

    public class OrderItemViewModel
    {
        public int MedicationId { get; set; }
        public string MedicationName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    // Request/Response Models for Services
    public class AppointmentRequest
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime PreferredDate { get; set; }
        public string PreferredTime { get; set; } = "";
        public string Reason { get; set; } = "";
        public string Notes { get; set; } = "";
    }

    public class PrescriptionRequest
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int MedicationId { get; set; }
        public string Dosage { get; set; } = "";
        public string Frequency { get; set; } = "";
        public string Duration { get; set; } = "";
        public string Instructions { get; set; } = "";
    }

    public class AppointmentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public int? AppointmentId { get; set; }
    }

    public class PrescriptionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public int? PrescriptionId { get; set; }
    }
}
