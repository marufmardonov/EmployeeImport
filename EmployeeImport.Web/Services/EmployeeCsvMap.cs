using CsvHelper.Configuration;
using EmployeeImport.Web.Models;

namespace EmployeeImport.Web.Services
{
    public class EmployeeCsvMap : ClassMap<Employee>
    {
        public EmployeeCsvMap()
        {
            Map(m => m.PayrollNumber).Name("Personnel_Records.Payroll_Number");
            Map(m => m.Forenames).Name("Personnel_Records.Forenames");
            Map(m => m.Surname).Name("Personnel_Records.Surname");
            Map(m => m.Telephone).Name("Personnel_Records.Telephone");
            Map(m => m.Mobile).Name("Personnel_Records.Mobile");
            Map(m => m.Address).Name("Personnel_Records.Address");
            Map(m => m.Address2).Name("Personnel_Records.Address_2");
            Map(m => m.Postcode).Name("Personnel_Records.Postcode");
            Map(m => m.EmailHome).Name("Personnel_Records.EMail_Home");

            // Dates need explicit formatting - CSV use DD/MM/YYYY
            Map(m => m.DateOfBirth)
                .Name("Personnel_Records.Date_of_Birth")
                .TypeConverterOption.Format("dd/MM/yyyy");

            Map(m => m.StartDate)
                .Name("Personnel_Records.Start_Date")
                .TypeConverterOption.Format("dd/MM/yyyy");

            // Id and CreatedAt are DB-generated, so we ignore them when importing from CSV
            Map(m => m.Id).Ignore();
            Map(m => m.CreatedAt).Ignore();
        }
    }
}
