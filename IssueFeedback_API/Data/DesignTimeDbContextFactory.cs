using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using IssueFeedback_API.Model;

namespace IssueFeedback_API.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDBContext>
    {
        public ApplicationDBContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDBContext>();
            optionsBuilder.UseSqlServer("Server=Ceciliacheng\\SQLEXPRESS;Database=IssueTrackerFinal;Trusted_Connection=True;TrustServerCertificate=True;");
            return new ApplicationDBContext(optionsBuilder.Options);
        }
    }
}