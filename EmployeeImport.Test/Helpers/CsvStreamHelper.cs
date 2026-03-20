using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeImport.Test.Helpers
{
    /// Builds in-memory CSV streams for tests.
    /// Keeps test methods clean — no raw string noise inline.
    public static class CsvStreamHelper
    {
        // The exact header the Real CSV uses
        public const string Header =
            "Personnel_Records.Payroll_Number," +
            "Personnel_Records.Forenames," +
            "Personnel_Records.Surname," +
            "Personnel_Records.Date_of_Birth," +
            "Personnel_Records.Telephone," +
            "Personnel_Records.Mobile," +
            "Personnel_Records.Address," +
            "Personnel_Records.Address_2," +
            "Personnel_Records.Postcode," +
            "Personnel_Records.EMail_Home," +
            "Personnel_Records.Start_Date";

        public static Stream ToStream(string csvContent)
        {
            // Wraps arbitrary CSV content in a UTF-8 MemoryStream.
            var bytes = Encoding.UTF8.GetBytes(csvContent);
            return new MemoryStream(bytes);
        }

        // Builds a complete valid CSV with one or more data rows.
        public static Stream BuildStream(params string[] dataRows)
        {
            var lines = new List<string> { Header };
            lines.AddRange(dataRows);
            return ToStream(string.Join("\n", lines));
        }

        // A reusable valid data row matching the sample CSV format
        public const string ValidRow1 =
            "COOP08,John,William,26/01/1955,12345678,987654231," +
            "12 Foreman road,London,GU12 6JW,nomadic20@hotmail.co.uk,18/04/2013";

        public const string ValidRow2 =
            "JACK13,Jerry,Jackson,11/05/1974,2050508,6987457," +
            "115 Spinney Road,Luton,LU33DF,gerry.jackson@bt.com,18/04/2013";
    }
}
