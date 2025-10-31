using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OzMed.Web.Models
{


    public class PatientCardViewModel
    {
        public int PatientId { get; set; }
        public string NationalId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }

        // Özet bilgiler
        public int TotalAdmissionCount { get; set; }
        public int ActiveAdmissionCount { get; set; }
        public DateTime? LastVisitDate { get; set; }
        
        public DateTime? ActiveAdmitAt { get; set; }
        public DateTime? DischargeDate { get; set; }
        public string? ActiveDoctorFullName { get; set; }
        public string? ActiveDepartmentName { get; set; }

        public List<Admission> Admissions { get; set; } = new List<Admission>();

        public bool HasActiveAdmission { get; set; } 
    }

}
