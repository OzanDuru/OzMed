using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OzMed.Web.Context;
using OzMed.Web.Models;

namespace OzMed.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly HastaKabulDbContext _context;

    public HomeController(ILogger<HomeController> logger, HastaKabulDbContext context)
    {
        _logger = logger;
        _context = context;
    }
   

    public IActionResult Index()
    {
        var dashboard =new DashboardViewModel();
        dashboard.TodayAdmissionsCount = _context.Admissions.Count(a => a.AdmissionDate.Date== DateTime.Today);
        dashboard.TodayAdmissions = _context.Admissions.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Department)
            .Where(a => a.AdmissionDate.Date == DateTime.Today).ToList();
        dashboard.MoreThan1MonthAdmissionsCount = _context.Admissions.Count(a => a.DischargeDate == null && a.AdmissionDate <= DateTime.Today.AddMonths(-1)); // 1 aydan uzun süredir yatan hastalar, bugüne 1 ay önceyi ekliyoruz ve kayıt tarihi bu tarihten küçük veya eşit olanları sayıyoruz.
        dashboard.MoreThan1MonthAdmissions = _context.Admissions.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Department)
            .Where(a => a.DischargeDate == null && a.AdmissionDate <= DateTime.Today.AddMonths(-1)).ToList();
        dashboard.TotalPatientsCount = _context.Patients.Count();
        dashboard.ActiveAdmissionsCount= _context.Admissions.Count(a => a.DischargeDate == null);

        var start = DateTime.Today;          // bugün 00:00
        var end   = start.AddDays(1); // yarın 00:00
        dashboard.OpenedAdmission = _context.Admissions.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Department)
            .Where(a => a.AdmissionDate >= start && a.AdmissionDate < end ).ToList();
        dashboard.ClosedAdmission = _context.Admissions.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Department)
            .Where(a => a.DischargeDate >= start && a.DischargeDate < end ).OrderByDescending(a =>a.DischargeDate).ToList();

        dashboard.NewPatients = _context.Patients.Where(p => p.DateOfCreation >= start && p.DateOfCreation < end).OrderByDescending(p => p.DateOfCreation).ToList();
        

        return View(dashboard);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
