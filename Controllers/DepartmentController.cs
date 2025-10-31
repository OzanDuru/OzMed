using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OzMed.Web.Context;
using OzMed.Web.Models;
//using OzMed.Web.Models.ViewModels;
// using WebSitem.Identity;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Authorization;


namespace OzMed.Web.Controllers
{

    public class DepartmentController : Controller
    {
        private readonly HastaKabulDbContext _context;

        public DepartmentController(HastaKabulDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var departments = _context.Departments.ToList();
            return View(departments);
        }


        public IActionResult Departments()
        {
            var departments = _context.Departments.Include(d => d.Doctors).OrderBy(d => d.Name).AsNoTracking().ToList();

            return View(departments);
        }




        public IActionResult CreateDepartment()
        {
            return View();
        }


        [HttpPost]
        public IActionResult CreateDepartment(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
            // Başarılı bir şekilde dosya kaydedildikten sonra yönlendirme yap
            TempData["SuccessMessage"] = "Tıbbi Birim  Kaydedildi.";
            return RedirectToAction("CreateDepartment");
        }



        public IActionResult ToggleDepartment(int id)
        {

            var department = _context.Departments.Include(d =>d.Doctors).FirstOrDefault(d => d.DepartmentId == id);
            if (department != null)
            {
                if (department.Doctors.Any(d => d.IsActive))
                {
                    TempData["ErrorMessage"] = "Bu departman aktif doktorlara sahip olduğu için devre dışı bırakılamaz.";
                    return RedirectToAction("Departments");
                }
                department.IsActive = !department.IsActive; // Durumu tersine çevir
                _context.SaveChanges(); // Değişiklikleri kaydet
            }
            return RedirectToAction("Departments");
        }



        public IActionResult EditDepartment(int id)
        {
            var department = _context.Departments.FirstOrDefault(d => d.DepartmentId == id); // İlgili departmanı veritabanından al
            return View(department);// View'e departman modelini gönder,methotu get olduğu için view ide açar
        }

        [HttpPost]
        public IActionResult EditDepartment(Department department) //post olduğu için view i açmaz, (Department department)->formdan gelen verileri alır
        {
            var departmentfromdb = _context.Departments.FirstOrDefault(d => d.DepartmentId == department.DepartmentId); //veritabanından ilgili departmanı alır)
            if (departmentfromdb != null)
            {
                departmentfromdb.Name = department.Name; //formdan gelen verilerle günceller
                _context.SaveChanges(); //değişiklikleri kaydeder
            }
            return RedirectToAction("Departments"); //işlemden sonra departmanlar sayfasına yönlendirir
        }
    }
}