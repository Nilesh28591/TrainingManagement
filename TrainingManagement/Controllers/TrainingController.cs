using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManagement.Dto;
using TrainingManagement.Models;

namespace TrainingManagement.Controllers
{
    public class TrainingController : Controller
    {
        private readonly TrainingManagementContext _context;

        public TrainingController(TrainingManagementContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(TrainingEmployeeDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Validation failed.";
                return RedirectToAction("GetEmployeesByOrganization");
            }

            // Check for duplicate training assignment
            foreach (var empId in dto.SelectedEmployeeIds)
            {
                bool duplicate = _context.TrainingEmployees
                    .Any(te => te.EmployeeId == empId &&
                               te.Training.TrainingDate == DateOnly.FromDateTime(dto.TrainingDate));

                if (duplicate)
                {
                    TempData["DuplicateError"] = "An employee cannot have multiple trainings on the same date.";
                    return RedirectToAction("GetEmployeesByOrganization");
                }
            }

            // If no duplicates found, add the training
            var training = new Training
            {
                TrainingDate = DateOnly.FromDateTime(dto.TrainingDate),
                Place = dto.Place,
                Purpose = dto.Purpose
            };

            _context.Training.Add(training);
            _context.SaveChanges();

            // Then add each selected employee to this training
            foreach (var empId in dto.SelectedEmployeeIds)
            {
                _context.TrainingEmployees.Add(new TrainingEmployee
                {
                    TrainingId = training.TrainingId,
                    EmployeeId = empId
                });
            }

            _context.SaveChanges();
            TempData["Success"] = "Training saved successfully.";
            return RedirectToAction("GetEmployeesByOrganization");
        }
        public IActionResult GetEmployeesByOrganization(List<int> orgIds, string searchTerm, string sortOrder)
        {
            var organizations = _context.Organizations.ToList();
            var employees = _context.Employees.ToList();

            var trainingsQuery = _context.Training
                .Include(t => t.TrainingEmployees)
                    .ThenInclude(te => te.Employee)
                        .ThenInclude(e => e.Organization)
                .AsQueryable();

           
            if (!string.IsNullOrEmpty(searchTerm))
            {
                trainingsQuery = trainingsQuery.Where(t =>
                    t.TrainingDate.ToString().Contains(searchTerm) ||
                    t.Purpose.Contains(searchTerm) ||
                    t.Place.Contains(searchTerm) ||
                    t.TrainingEmployees.Any(te =>
                        te.Employee.EnployeeName.Contains(searchTerm) ||
                        te.Employee.Organization.OrganisationName.Contains(searchTerm)
                    )
                );
            }

            
            trainingsQuery = sortOrder switch
            {
                "date_asc" => trainingsQuery.OrderBy(t => t.TrainingDate),
                "date_desc" => trainingsQuery.OrderByDescending(t => t.TrainingDate),
                "place_asc" => trainingsQuery.OrderBy(t => t.Place),
                "place_desc" => trainingsQuery.OrderByDescending(t => t.Place),
                _ => trainingsQuery.OrderBy(t => t.TrainingId)
            };

            var trainings = trainingsQuery.ToList();

            var trainingViewModels = trainings.Select(t => new TrainingViewModel
            {
                TrainingId = t.TrainingId,
                TrainingDate = t.TrainingDate,
                Place = t.Place,
                Purpose = t.Purpose,
                TrainingEmployees = t.TrainingEmployees.ToList(),
                OrganizationNames = string.Join(", ", t.TrainingEmployees
                    .Where(te => te.Employee?.Organization != null)
                    .Select(te => te.Employee.Organization.OrganisationName)
                    .Distinct())
            }).ToList();

            ViewBag.Organizations = organizations.Select(o => new SelectListItem
            {
                Value = o.OrganizationId.ToString(),
                Text = o.OrganisationName
            }).ToList();

            ViewBag.Employees = employees.Select(e => new SelectListItem
            {
                Value = e.EmployeeId.ToString(),
                Text = e.EnployeeName
            }).ToList();

            ViewBag.EmployeeDetails = employees.Select(e => new { e.EmployeeId, e.OrganizationId }).ToList();

            ViewBag.Trainings = trainingViewModels;
            // Preserve search/sort values
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SortOrder = sortOrder;

            return View();
        }
        [HttpGet]
        public IActionResult GetTrainingById(int id)
        {
            var training = _context.Training
         .Where(t => t.TrainingId == id)
         .Select(t => new
         {
             t.TrainingId,
             TrainingDate = t.TrainingDate.HasValue
                 ? t.TrainingDate.Value.ToDateTime(TimeOnly.MinValue).ToString("yyyy-MM-dd")
                 : "",
             t.Place,
             t.Purpose,
             SelectedEmployeeIds = t.TrainingEmployees
                 .Where(te => te.EmployeeId != null)
                 .Select(te => te.EmployeeId.Value)
                 .ToList(),
             SelectedOrganizationIds = t.TrainingEmployees
                 .Where(te => te.Employee != null && te.Employee.OrganizationId != null)
                 .Select(te => te.Employee.OrganizationId.Value)
                 .Distinct()
                 .ToList()
         })
         .FirstOrDefault();

            if (training == null)
                return NotFound();

            return Json(training);
        }
        [HttpPost]
        public IActionResult EditTraining(TrainingDto model)
        {
            var training = _context.Training
                .Include(t => t.TrainingEmployees)
                .FirstOrDefault(t => t.TrainingId == model.TrainingId);

            if (training != null)
            {
                training.TrainingDate = DateOnly.FromDateTime(model.TrainingDate ?? DateTime.Now);
                training.Place = model.Place;
                training.Purpose = model.Purpose;

                // Remove old TrainingEmployees
                _context.TrainingEmployees.RemoveRange(training.TrainingEmployees);

                // Add new selected employees
                training.TrainingEmployees = model.SelectedEmployeeIds
                    .Select(eid => new TrainingEmployee { EmployeeId = eid, TrainingId = training.TrainingId })
                    .ToList();

                _context.SaveChanges();
            }

            return RedirectToAction("GetEmployeesByOrganization");
        }


        [HttpPost]
        public IActionResult DeleteTraining(int id)
        {
            var training = _context.Training
                .Include(t => t.TrainingEmployees)
                .FirstOrDefault(t => t.TrainingId == id);

            if (training == null)
            {
                TempData["Error"] = "Training not found.";
                return RedirectToAction("GetEmployeesByOrganization");
            }

            
            _context.TrainingEmployees.RemoveRange(training.TrainingEmployees);
            _context.Training.Remove(training);
            _context.SaveChanges();

            TempData["Success"] = "Training deleted successfully.";
            return RedirectToAction("GetEmployeesByOrganization");
        }
    
       
        [HttpPost]
        public IActionResult AddOrganization(Organization organization)
        {
            if (ModelState.IsValid)
            {
                _context.Organizations.Add(organization);
                _context.SaveChanges();
                TempData["Success"] = "Organization added successfully.";
            }
            return RedirectToAction("GetEmployeesByOrganization");
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();
                TempData["Success"] = "Employee added successfully.";
            }
            return RedirectToAction("GetEmployeesByOrganization");
        }
    }
}
