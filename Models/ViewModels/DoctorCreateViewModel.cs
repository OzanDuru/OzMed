using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace OzMed.Web.Models
{
    public class DoctorCreateViewModel
    {

        public string Name { get; set; } = null!;

        public string Surname { get; set; } = null!;
        public int DepartmentId { get; set; }
        
        public IEnumerable<SelectListItem> Departments { get; set; } 
        = Enumerable.Empty<SelectListItem>();
}
    }
