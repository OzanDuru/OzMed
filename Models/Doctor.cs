using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace OzMed.Web.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(50)]
        public string Surname { get; set; } = null!;


        [Required]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
    }
}

