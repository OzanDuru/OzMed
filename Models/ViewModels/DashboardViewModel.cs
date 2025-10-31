using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace OzMed.Web.Models
{
    public class DashboardViewModel
    {
        public int TodayAdmissionsCount { get; set; }
        public List<Admission> TodayAdmissions { get; set; } = new List<Admission>(); // Bugün yapılan tüm kabul işlemlerini tutar
        public int TotalPatientsCount { get; set; }
        public int ActiveAdmissionsCount { get; set; }
        public int MoreThan1MonthAdmissionsCount { get; set; }
        public List<Admission> MoreThan1MonthAdmissions { get; set; } = new List<Admission>(); // 1 aydan uzun süredir yatan hastalar
        public List<Admission> OpenedAdmission { get; set; } = new List<Admission>();
        public List<Admission> ClosedAdmission { get; set; } = new List<Admission>();
        public List<Patient> NewPatients { get; set; } = new List<Patient>();
        

    }
}
