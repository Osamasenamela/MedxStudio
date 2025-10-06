using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class AuditLog
    {
        [Key]
        public int AuditID { get; set; }
        public int? UserID { get; set; }
        public string TableName { get; set; }
        public int? RecordID { get; set; }
        public string Action { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public DateTime Timestamp { get; set; }
        public string IPAddress { get; set; }

        public virtual User User { get; set; }
    }
}

