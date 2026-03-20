using EmployeeImport.Web.Data;
using EmployeeImport.Web.Models;
using EmployeeImport.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeImport.Web.Controllers
{
    /// Handles the single-page employee import UI.
    /// GET  /Employee       — renders the page with the current employee list
    /// POST /Employee/Import — processes the uploaded CSV file
    /// POST /Employee/Edit  — saves inline edits from DataTables
    public class EmployeeController : Controller
    {
        private readonly ICsvImportService _importService;
        private readonly AppDbContext _db;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(
            ICsvImportService importService,
            AppDbContext db,
            ILogger<EmployeeController> logger)
        {
            _importService = importService;
            _db = db;
            _logger = logger;
        }

        // GET /Employee
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vm = await BuildViewModelAsync();
            return View(vm);
        }

        // POST /Employee/Import
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Please select a CSV file to upload.");
                return View("Index", await BuildViewModelAsync());
            }

            if (!Path.GetExtension(file.FileName)
                .Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(string.Empty, "Only .csv files are allowed.");
                return View("Index", await BuildViewModelAsync());
            }

            ImportResult result;

            try
            {
                // Process the uploaded file using the import service
                await using var stream = file.OpenReadStream();
                result = await _importService.ImportAsync(stream);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error during CSV import.");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred during import. Please check the file and try again.");
                return View("Index", await BuildViewModelAsync());
            }

            var vm = await BuildViewModelAsync();
            vm.ImportSummary = new ImportSummary
            {
                SuccessCount = result.SuccessCount,
                SkippedCount = result.SkippedCount,
                Errors = result.Errors
            };

            return View("Index", vm);
        }

        // POST /Employee/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            string forenames,
            string surname,
            string? telephone,
            string? mobile,
            string address,
            string? address2,
            string postcode,
            string emailHome)
        {
            var employee = await _db.Employees.FindAsync(id);
            if (employee == null)
                return NotFound(new { error = $"Employee {id} not found." });

            // Apply changes from the edit form
            employee.Forenames = forenames?.Trim() ?? employee.Forenames;
            employee.Surname = surname?.Trim() ?? employee.Surname;
            employee.Telephone = telephone?.Trim();
            employee.Mobile = mobile?.Trim();
            employee.Address = address?.Trim() ?? employee.Address;
            employee.Address2 = address2?.Trim();
            employee.Postcode = postcode?.Trim() ?? employee.Postcode;
            employee.EmailHome = emailHome?.Trim();

            await _db.SaveChangesAsync();

            _logger.LogInformation("Employee {Id} updated successfully.", id);

            // Return the updated employee data for DataTables to refresh the row
            return Ok(new
            {
                employee.Id,
                employee.PayrollNumber,
                employee.Forenames,
                employee.Surname,
                employee.Telephone,
                employee.Mobile,
                employee.Address,
                employee.Address2,
                employee.Postcode,
                employee.EmailHome,
                DateOfBirth = employee.DateOfBirth.ToString("dd/MM/yyyy"),
                StartDate = employee.StartDate.ToString("dd/MM/yyyy")
            });
        }

        // Helper Methods
        /// Builds the base view model with employees sorted by surname.
        /// Extracted to avoid duplicating the DB query across actions.
        private async Task<EmployeeViewModel> BuildViewModelAsync()
        {
            var employees = await _db.Employees
                .OrderBy(e => e.Surname)
                .ThenBy(e => e.Forenames)
                .AsNoTracking()
                .ToListAsync();

            return new EmployeeViewModel { Employees = employees };
        }
    }
}
