namespace EmployeeImport.Web.Services
{
    public interface ICsvImportService
    {
        Task<ImportResult> ImportAsync(Stream csvStream);
    }

    // Carries outcome of the import operation, including counts of successes and skips, and any error messages
    public record ImportResult
    (
        int SuccessCount,
        int SkippedCount,
        List<string> Errors
    );
}
