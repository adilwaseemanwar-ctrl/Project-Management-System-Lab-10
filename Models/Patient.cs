using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital_Management_System_Lab10_API.Models
{
    [Table("patients")]
    public class Patient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string PatientName { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string PatientNumber { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string DoctorName { get; set; } = string.Empty;

        [Required, Column(TypeName = "date")]
        public DateTime VisitDate { get; set; } = DateTime.Today;

        [Required, StringLength(30)]
        public string TreatmentStatus { get; set; } = "Admitted";
    }
}
