using System.ComponentModel.DataAnnotations;


namespace OzMed.Web.Models
{
    public class Admission
    {
        public int AdmissionId { get; set; }

        [Required]
        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        public DateTime AdmissionDate { get; set; } = DateTime.Now;
        public DateTime? DischargeDate { get; set; }

        public bool IsActive { get; set; } = true; // en başta aktif olrak başlatıyoruz


        public string? Notes { get; set; }


    }
}