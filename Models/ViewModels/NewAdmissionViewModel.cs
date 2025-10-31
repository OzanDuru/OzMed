using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace OzMed.Web.Models
{
    public class NewAdmissionViewModel
    {
        public int PatientId { get; set; }
        public string Name { get; set; } = null!;

        public string Surname { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public DateTime AdmissionDate { get; set; }
        
        public int DepartmentId { get; set; }
        public int DoctorId { get; set; }

        public IEnumerable<SelectListItem> Departments { get; set; }
        = Enumerable.Empty<SelectListItem>();

        public IEnumerable<SelectListItem> Doctors { get; set; }
        = Enumerable.Empty<SelectListItem>();
        public string? Notes { get; set; }
}
    }
