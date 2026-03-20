using CsvHelper;
using CsvHelper.Configuration;
using EmployeeImport.Web.Data;
using EmployeeImport.Web.Models;
using System.Globalization;

namespace EmployeeImport.Web.Services
{

    /// Reads a CSV stream, maps rows to Employee entities via EmployeeCsvMap,
    /// skips duplicates by PayrollNumber, and bulk-inserts new records.
    public class CsvImportService : ICsvImportService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<CsvImportService> _logger;

        public CsvImportService(AppDbContext db, ILogger<CsvImportService> logger)
        {
            _db = db;
            _logger = logger; 
        }

        public async Task<ImportResult> ImportAsync(Stream csvStream)
        {
            var errors = new List<string>();
            var toInsert = new List<Employee>();
            int skipped = 0;

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                // Trim whitespace from fields
                TrimOptions = TrimOptions.Trim,
                // Don't throw on missing fields, just log them
                IgnoreBlankLines = true,
                // Log bad data instead of throwing exceptions
                BadDataFound = ctx => 
                    _logger.LogWarning("Bad CSV data at row {Row}: {Field}",
                        ctx.Context.Parser.Row, ctx.Field)
            };

            using var reader = new StreamReader(csvStream);
            using var csv = new CsvReader(reader, config);

            csv.Context.RegisterClassMap<EmployeeCsvMap>();
            // Get all records, but handle exceptions for individual rows
            var records = csv.GetRecords<Employee>();

            // Load existing PayrollNumbers to skip duplicates
            var existingPayrollNumbers = _db.Employees
                .Select(e => e.PayrollNumber)
                .ToHashSet();

            foreach (var record in records)
            {
                try
                {
                    // Skip if this payroll number already exists in the DB
                    if (existingPayrollNumbers.Contains(record.PayrollNumber))
                    {
                        skipped++;
                        _logger.LogInformation(
                            "Skipped duplicate PayrollNumber: {PayrollNumber}",
                            record.PayrollNumber);
                        continue;
                    }

                    record.CreatedAt = DateTime.UtcNow;
                    toInsert.Add(record);

                    // Add to the set to prevent duplicates within the same import batch
                    existingPayrollNumbers.Add(record.PayrollNumber);
                }
                catch (Exception ex)
                {
                    var msg = $"Row {csv.Context.Parser.Row}: {ex.Message}";
                    errors.Add(msg);
                    _logger.LogError(ex, "Failed to process CSV row {Row}", csv.Context.Parser.Row);
                }
            }

            if (toInsert.Count > 0)
            {
                await _db.Employees.AddRangeAsync(toInsert);
                await _db.SaveChangesAsync();
            }

            return new ImportResult
            (
                toInsert.Count,
                skipped,
                errors
            );
        }
    }
}
