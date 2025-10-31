using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace OzMed.Web.Models
{
    public class EditPatientCardViewModel
    {
        public int PatientId { get; set; }
        public string Name { get; set; } = null!;

        public string Surname { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }



    }

}
