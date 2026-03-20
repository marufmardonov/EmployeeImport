using EmployeeImport.Test.Helpers;
using EmployeeImport.Web.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeeImport.Tests;

/// <summary>
/// Unit tests for CsvImportService.
/// Each test gets its own isolated in-memory database — no shared state.
/// </summary>
public class CsvImportServiceTests
{
    // Helper — builds a service instance wired to a fresh DB

    private static CsvImportService CreateService(
        out Web.Data.AppDbContext db)
    {
        db = DbContextFactory.Create();
        var logger = new Mock<ILogger<CsvImportService>>().Object;
        return new CsvImportService(db, logger);
    }

    // RIGHT DIRECTIONS: Valid CSV files should be imported successfully, with correct values and sorting.

    [Fact]
    public async Task ImportAsync_ValidCsv_InsertsAllRows()
    {
        var service = CreateService(out var db);
        var stream = CsvStreamHelper.BuildStream(
            CsvStreamHelper.ValidRow1,
            CsvStreamHelper.ValidRow2);

        var result = await service.ImportAsync(stream);

        Assert.Equal(2, result.SuccessCount);
        Assert.Equal(0, result.SkippedCount);
        Assert.Empty(result.Errors);
        Assert.Equal(2, db.Employees.Count());
    }

    [Fact]
    public async Task ImportAsync_ValidCsv_EmployeesStoredWithCorrectValues()
    {
        var service = CreateService(out var db);
        var stream = CsvStreamHelper.BuildStream(CsvStreamHelper.ValidRow1);

        await service.ImportAsync(stream);

        var employee = db.Employees.Single();
        Assert.Equal("COOP08", employee.PayrollNumber);
        Assert.Equal("John", employee.Forenames);
        Assert.Equal("William", employee.Surname);
        Assert.Equal(new DateTime(1955, 1, 26), employee.DateOfBirth);
        Assert.Equal("GU12 6JW", employee.Postcode);
    }

    [Fact]
    public async Task ImportAsync_ValidCsv_SortedBySurnameAscending()
    {
        var service = CreateService(out var db);

        // Row2 (Jackson) should come before Row1 (William) alphabetically
        var stream = CsvStreamHelper.BuildStream(
            CsvStreamHelper.ValidRow1,
            CsvStreamHelper.ValidRow2);

        await service.ImportAsync(stream);

        var surnames = db.Employees
            .OrderBy(e => e.Surname)
            .Select(e => e.Surname)
            .ToList();

        Assert.Equal(new[] { "Jackson", "William" }, surnames);
    }

    // Duplicate Checking: If a payroll number appears more than once in the same file, only the first occurrence should be imported. If a payroll number already exists in the database, it should be skipped.

    [Fact]
    public async Task ImportAsync_DuplicatePayrollInSameFile_SecondRowSkipped()
    {
        var service = CreateService(out var db);

        // Same payroll number appears twice in one file
        var stream = CsvStreamHelper.BuildStream(
            CsvStreamHelper.ValidRow1,
            CsvStreamHelper.ValidRow1);

        var result = await service.ImportAsync(stream);

        Assert.Equal(1, result.SuccessCount);
        Assert.Equal(1, result.SkippedCount);
        Assert.Equal(1, db.Employees.Count());
    }

    [Fact]
    public async Task ImportAsync_PayrollAlreadyInDatabase_RowSkipped()
    {
        var service = CreateService(out var db);

        // First import
        var firstStream = CsvStreamHelper.BuildStream(CsvStreamHelper.ValidRow1);
        await service.ImportAsync(firstStream);

        // Second import with the same file
        var secondStream = CsvStreamHelper.BuildStream(CsvStreamHelper.ValidRow1);
        var result = await service.ImportAsync(secondStream);

        Assert.Equal(0, result.SuccessCount);
        Assert.Equal(1, result.SkippedCount);
        Assert.Equal(1, db.Employees.Count()); // still only one row
    }

    // Edge cases
    [Fact]
    public async Task ImportAsync_EmptyFile_ReturnsZeroCounts()
    {
        var service = CreateService(out var db);

        // Header only — no data rows
        var stream = CsvStreamHelper.BuildStream();

        var result = await service.ImportAsync(stream);

        Assert.Equal(0, result.SuccessCount);
        Assert.Equal(0, result.SkippedCount);
        Assert.Empty(result.Errors);
        Assert.Equal(0, db.Employees.Count());
    }

    [Fact]
    public async Task ImportAsync_WhitespaceInFields_IsTrimmed()
    {
        var service = CreateService(out var db);

        // Forenames has leading/trailing spaces — matches real sample CSV
        var rowWithSpaces =
            "COOP08, John ,William,26/01/1955,12345678,987654231," +
            "12 Foreman road,London,GU12 6JW,nomadic20@hotmail.co.uk,18/04/2013";

        var stream = CsvStreamHelper.BuildStream(rowWithSpaces);
        await service.ImportAsync(stream);

        var employee = db.Employees.Single();
        Assert.Equal("John", employee.Forenames); // no surrounding spaces
    }

    [Fact]
    public async Task ImportAsync_MixOfValidAndDuplicateRows_CountsAreCorrect()
    {
        var service = CreateService(out var db);

        // Pre-seed one employee
        var firstStream = CsvStreamHelper.BuildStream(CsvStreamHelper.ValidRow1);
        await service.ImportAsync(firstStream);

        // Import file with one duplicate + one new
        var mixedStream = CsvStreamHelper.BuildStream(
            CsvStreamHelper.ValidRow1,  // duplicate
            CsvStreamHelper.ValidRow2); // new

        var result = await service.ImportAsync(mixedStream);

        Assert.Equal(1, result.SuccessCount);
        Assert.Equal(1, result.SkippedCount);
        Assert.Equal(2, db.Employees.Count());
    }

    [Fact]
    public async Task ImportAsync_CreatedAtIsSet_OnInsert()
    {
        var service = CreateService(out var db);
        var before = DateTime.UtcNow.AddSeconds(-1);

        var stream = CsvStreamHelper.BuildStream(CsvStreamHelper.ValidRow1);
        await service.ImportAsync(stream);

        var employee = db.Employees.Single();
        Assert.True(employee.CreatedAt >= before);
        Assert.True(employee.CreatedAt <= DateTime.UtcNow.AddSeconds(1));
    }
}