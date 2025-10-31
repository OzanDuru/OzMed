using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using OzMed.Web.Context;
using OzMed.Web.Models;


namespace OzMed.Web.Controllers
{

    public class PatientController : Controller
    {
        private readonly HastaKabulDbContext _context;


        public PatientController(HastaKabulDbContext context, ILogger<PatientController> log)
        {
            _context = context;

        }

        public IActionResult CreatePatient()
        {
            var model = new PatientCardViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreatePatient(PatientCardViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var tc = model.NationalId.Trim();

            var existingPatient = _context.Patients
                .FirstOrDefault(p => p.NationalId == tc);

            if (existingPatient != null)
            {
                TempData["ErrorMessage"] = "Bu T.C. ile hasta zaten kayıtlı.";
                return View(model);
            }

            var patient = new Patient
            {
                Name = model.FirstName.Trim(),
                Surname = model.LastName.Trim(),
                NationalId = tc,
                Phone = model.Phone?.Trim(),
                Address = model.Address?.Trim()
            };

            _context.Patients.Add(patient);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Hasta kaydı başarıyla eklendi.";

            return RedirectToAction("CreatePatient");
        }

        public IActionResult SearchPatient(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return View(new List<Patient>());
            }
            string normalizedSearch = searchTerm.Replace(" ", "").Trim();

            var patients = _context.Patients
                .Where(n =>
                    n.Name.Contains(searchTerm) ||
                    n.Surname.Contains(searchTerm) ||
                    n.NationalId.Contains(searchTerm) ||
                    (string.Concat(n.Name.Trim(), n.Surname.Trim()).Contains(normalizedSearch))
                )
                .ToList();
            return View(patients);
        }


        public IActionResult PatientCard(int id)
        {
            // 1) Hastayı çek
            var patient = _context.Patients
                .AsNoTracking()
                .FirstOrDefault(p => p.PatientId == id);

            if (patient == null)
                return NotFound();

            var vm = new PatientCardViewModel();
            vm.PatientId = patient.PatientId;
            vm.NationalId = patient.NationalId;
            vm.FirstName = patient.Name;
            vm.LastName = patient.Surname;
            vm.Phone = patient.Phone;
            vm.Address = patient.Address;

            vm.TotalAdmissionCount = _context.Admissions.Count(a => a.PatientId == id);
            vm.ActiveAdmissionCount = _context.Admissions.Count(a => a.PatientId == id && a.DischargeDate == null && a.DischargeDate != null);
            vm.HasActiveAdmission = vm.ActiveAdmissionCount > 0;

            vm.Admissions = _context.Admissions
                .AsNoTracking()
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                    .Where(a => a.PatientId == id)
                    .OrderByDescending(a => a.AdmissionDate)
                    .ToList();

            vm.LastVisitDate = vm.Admissions
                .Select(a => a.DischargeDate ?? a.AdmissionDate)  // null ise AdmissionDate kullan
                .OrderByDescending(d => d)                       // tarihleri büyükten küçüğe sırala
                .FirstOrDefault();                               // en günceli al

            return View(vm);

        }

        [HttpGet]
        public IActionResult NewAdmission(int patientId)
        {
            var patient = _context.Patients
                .AsNoTracking()
                .FirstOrDefault(p => p.PatientId == patientId);

            var vm = new NewAdmissionViewModel
            {
                Departments = GetDepartmentItems(),
                Doctors = GetDoctorItems()
            };

            vm.PatientId = patientId;

            vm.Name = patient.Name;
            vm.Surname = patient.Surname;
            vm.NationalId = patient.NationalId;


            return View(vm);
        }

        private IEnumerable<SelectListItem> GetDepartmentItems()
        {
            return _context.Departments
                .AsNoTracking()
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem
                {
                    Value = d.DepartmentId.ToString(),
                    Text = d.Name
                })
                .ToList();
        }
        private IEnumerable<SelectListItem> GetDoctorItems()
        {
            return _context.Doctors
                .AsNoTracking()
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem
                {
                    Value = d.DoctorId.ToString(),
                    Text = d.Name + " " + d.Surname + " (" + d.Department.Name + ")"
                })
                .ToList();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NewAdmission(NewAdmissionViewModel model)
        {
            _context.Admissions.Add(new Admission
            {
                PatientId = model.PatientId,
                DoctorId = model.DoctorId,
                AdmissionDate = DateTime.Now,
                Notes = model.Notes?.Trim(),
                IsActive = true
            });
            _context.SaveChanges();


            return RedirectToAction("PatientCard", new { id = model.PatientId });
        }

        [HttpGet]
        public IActionResult EditPatientCard(int id)
        {
            if (id <= 0) return BadRequest();

            var patient = _context.Patients
                .Include(p => p.Admissions)
                .FirstOrDefault(p => p.PatientId == id);

            if (patient == null) return NotFound();

            var vm = new EditPatientCardViewModel
            {
                PatientId = patient.PatientId,
                NationalId = patient.NationalId,
                Name = patient.Name,
                Surname = patient.Surname,
                Phone = patient.Phone,
                Address = patient.Address,
                Notes = patient.Admissions
                                .OrderByDescending(a => a.AdmissionDate)
                                .Select(a => a.Notes)
                                .FirstOrDefault()
            };

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPatientCard(EditPatientCardViewModel model)
        {
            var patient = _context.Patients
                 .Include(p => p.Admissions)
                 .FirstOrDefault(p => p.PatientId == model.PatientId);
            if (patient == null) return NotFound();

            patient.Name = model.Name.Trim();
            patient.Surname = model.Surname.Trim();
            patient.NationalId = model.NationalId.Trim();
            patient.Phone = model.Phone?.Trim();
            patient.Address = model.Address?.Trim();
            patient.Admissions
                .OrderByDescending(a => a.AdmissionDate)
                .FirstOrDefault()!.Notes = model.Notes?.Trim();


            _context.SaveChanges();



            return RedirectToAction("PatientCard", new { id = model.PatientId });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CloseCard(int id)
        {
            var adm = _context.Admissions.FirstOrDefault(x => x.AdmissionId == id);
            if (adm == null) return NotFound();

            if (adm.DischargeDate == null)
                adm.DischargeDate = DateTime.Now; // kapat

            adm.IsActive = false;
            _context.SaveChanges();
            return RedirectToAction("PatientCard", new { id = adm.PatientId });
        }

        public IActionResult AdmissionDetails(int id)
        {
            var admission = _context.Admissions
                .AsNoTracking() // Bu sorguda sadece okuma yapacağımız için AsNoTracking kullanıyoruz çünkü performansı artırır.
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                .FirstOrDefault(a => a.AdmissionId == id);
            if (admission == null)
                return NotFound();
            var vm = new AdmissonDetailsViewModel();
            vm.AdmissionId = admission.AdmissionId;
            vm.PatientId = admission.PatientId;
            vm.PatientNameSurname = admission.Patient.Name + " " + admission.Patient.Surname;
            vm.NationalId = admission.Patient.NationalId;
            vm.DoktorNameSurname = admission.Doctor.Name + " " + admission.Doctor.Surname;
            vm.DepartmentName = admission.Doctor.Department.Name;
            vm.AdmissionDate = admission.AdmissionDate;
            vm.DischargeDate = admission.DischargeDate?.ToString("g");
            vm.AdmissionNote = admission.Notes;
            vm.IsActive = admission.IsActive;
            return View(vm);



        }
        public IActionResult MoreThenOneMonthAdmission()
            {
                var threshold = DateTime.Today.AddMonths(-1);

                var admissions = _context.Admissions
                    .AsNoTracking()
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor).ThenInclude(d => d.Department)
                    .Where(a => a.DischargeDate == null && a.AdmissionDate <= threshold)
                    .OrderBy(a => a.AdmissionDate)
                    .ToList();

                
                return View(admissions);
            }





            
    

    }
}