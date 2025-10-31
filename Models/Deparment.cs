using  System.ComponentModel.DataAnnotations;
namespace OzMed.Web.Models
{

    public class Department
    {
        public int DepartmentId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Doctor> Doctors { get; set; }
    }
}