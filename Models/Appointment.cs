using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCAMiniProject.Models
{
    [Table("Appointment", Schema = "Healthcare")]
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }

        public DateTime Date { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; }

        [StringLength(100)]
        public string DoctorName { get; set; }

        public ICollection<LabOrder> LabOrders { get; set; } = new List<LabOrder>();
    }
}
