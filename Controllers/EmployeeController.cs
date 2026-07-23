using EmployeeManagement.DAL;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeRepository _employeeRepository;

        public EmployeeController(EmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }


        public IActionResult Index(
            string searchText="",
            int pageNumber = 1,
            string sortColumn = "EmployeeId",
            string sortOrder = "ASC")
        {
            int pageSize = 10;

            var employees = _employeeRepository.GetEmployeesWithPagingSorting(
                pageNumber,
                pageSize,
                
                sortOrder,
              searchText);

            int totalRecords = _employeeRepository.GetTotalEmployeeCount(searchText);
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            ViewBag.PageNumber = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortOrder = sortOrder;
            ViewBag.NextSortOrder = sortOrder == "ASC" ? "DESC" : "ASC";
            ViewBag.SearchText = searchText;
            return View(employees);
        }
        public IActionResult Edit(int id)
        {
            var employee = _employeeRepository.GetEmployeeById(id);
            ViewBag.Departments = new List<string>
    {
        "IT",
        "HR",
        "Finance",
        "Sales",
        "Admin"
    };

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }
        public IActionResult Delete(int id)
        {
            _employeeRepository.DeleteEmployee(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = new List<string>
    {
        "IT",
        "HR",
        "Finance",
        "Sales",
        "Admin"
    };

            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _employeeRepository.InsertEmployee(employee);
                return RedirectToAction("Index");
            }

            ViewBag.Departments = new List<string>
    {
        "IT",
        "HR",
        "Finance",
        "Sales",
        "Admin"
    };

            return View(employee);
        }
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _employeeRepository.UpdateEmployee(employee);
                return RedirectToAction("Index");
            }

            return View(employee);
        }
    }
}