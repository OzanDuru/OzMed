using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace OzMed.Web.Models
{
    public class Patient
    {
        public int PatientId { get; set; }

        [Required, StringLength(11, MinimumLength = 11)]
        public string NationalId { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }
        
        [Required, MaxLength(50)]
        public string Surname { get; set; }

        
        public string? Phone { get; set; } // Telefon numarası isteğe bağlı olabilir
        public string? Address { get; set; }    // Adres isteğe bağlı olabilir
        public DateTime DateOfCreation { get; set; } = DateTime.Now;

        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
        public bool HasActiveAdmission => Admissions?.Any(a => a.IsActive) == true;



       

    }
}