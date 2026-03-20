using EmployeeImport.Web.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeImport.Test.Helpers
{
    /// Creates a fresh, isolated AppDbContext backed by SQLite in-memory
    /// for each test. Each call produces a completely independent database.
    public static class DbContextFactory
    {
        public static AppDbContext Create()
        {
            // Open the connection explicitly and keep it open
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new AppDbContext(options);

            // Now EnsureCreated writes the schema to the open connection
            // and it stays there for the lifetime of this context instance
            context.Database.EnsureCreated();

            return context;
        }
    }
}
