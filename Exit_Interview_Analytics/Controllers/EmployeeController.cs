using Exit_Interview_Analytics.Data;
using Exit_Interview_Analytics.Models;
using Microsoft.AspNetCore.Mvc;

namespace Exit_Interview_Analytics.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();

                ViewBag.SuccessMessage = "Employee details submitted and saved successfully!";
                return View("Details", employee);
            }
            return View(employee);
        }

        public IActionResult Details(Employee employee)
        {
            return View(employee);
        }
    }
}
