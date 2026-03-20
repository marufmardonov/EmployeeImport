namespace EmployeeImport.Web.Models
{
    /// Carries the full page state to the view — upload form result
    /// and the employee grid data in one object.
    public class EmployeeViewModel
    {
        public ImportSummary? ImportSummary { get; set; }
        public List<Employee> Employees { get; set; } = new();
    }

    // Describes the outcome of an import operation, including counts of successes and skips, and any error messages.
    public class ImportSummary
    {
        public int SuccessCount { get; init; }
        public int SkippedCount { get; init; }
        public List<string> Errors { get; init; } = new();

        public bool HasErrors => Errors.Count > 0;

        public bool WasProcessed => SuccessCount > 0 || SkippedCount > 0;
    }
}
