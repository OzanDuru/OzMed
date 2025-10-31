using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace OzMed.Web.Models
{
    public class AdmissonDetailsViewModel
    {
        public int AdmissionId { get; set; }
        public int PatientId { get; set; }
        public string PatientNameSurname { get; set; }
        public string NationalId { get; set; }
        public string DoktorNameSurname { get; set; }
        public string DepartmentName { get; set; }
        public DateTime AdmissionDate { get; set; }
        public string? DischargeDate { get; set; }
        public string? AdmissionNote { get; set; }

        public bool IsActive { get; set; }


    }
}
