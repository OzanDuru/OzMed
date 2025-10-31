using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OzMed.Web.Context;
using OzMed.Web.Models; 

namespace OzMed.Web.Controllers
{

    public class DoctorController : Controller
    {
        private readonly HastaKabulDbContext _context;

        public DoctorController(HastaKabulDbContext context)
        {
            _context = context;
        }
        public IActionResult Doctors()
        {
            var doctors = _context.Doctors.Include(d => d.Department).OrderBy(d => d.Name).AsNoTracking().ToList();
            return View(doctors);
        }

        // [HttpGet]
        // public IActionResult CreateDoctor()
        // {
        //     ViewBag.Departments = new SelectList(
        //         _context.Departments.OrderBy(x => x.Name).ToList(),
        //         "DepartmentId", "Name"
        //     );
        //     return View(new DoctorCreateViewModel());
        // }


        [HttpGet]
        public IActionResult CreateDoctor()
        {
            var vm = new DoctorCreateViewModel
            {
                Departments = GetDepartmentItems()
            };
            return View(vm);
        }


        private IEnumerable<SelectListItem> GetDepartmentItems()
        {
            return _context.Departments
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem
                {
                    Value = d.DepartmentId.ToString(),
                    Text = d.Name
                })
                .ToList();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateDoctor(DoctorCreateViewModel model)
        {

            _context.Doctors.Add(new Doctor
            {
                Name = model.Name.Trim(),
                Surname = model.Surname.Trim(),
                DepartmentId = model.DepartmentId
            });
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Doktor oluşturuldu.";

            return RedirectToAction(nameof(CreateDoctor));
        }


        public IActionResult Doctor()
        {

            var doctors = _context.Doctors.Include(d => d.Department).OrderBy(d => d.Name).AsNoTracking().ToList();
            return View(doctors);
        }

        [HttpPost]
        
       public IActionResult ToggleDoctorStatus(int id)
{
    // Doktoru admissions ile birlikte getir
    var doctor = _context.Doctors
        .Include(d => d.Admissions)
        .FirstOrDefault(d => d.DoctorId == id);

    if (doctor == null)
    {
        return NotFound();
    }

    // Eğer doktorun aktif admission'u varsa durumunu değiştirme
    if (doctor.Admissions.Any(a => a.IsActive))
    {
        TempData["ErrorMessage"] = "Doktorun aktif kaydı olduğu için pasife alınamadı.";
        return RedirectToAction(nameof(Doctors));
    }

    // Aksi halde aktiflik durumunu tersine çevir
    doctor.IsActive = !doctor.IsActive;
    _context.SaveChanges();

    TempData["SuccessMessage"] = "Doktor durumu güncellendi.";
    return RedirectToAction(nameof(Doctors));
}

        


    }

}