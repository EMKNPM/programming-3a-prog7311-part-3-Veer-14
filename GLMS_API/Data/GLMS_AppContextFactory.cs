using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GLMS_API.Data
{
    public class GLMS_AppContextFactory
        : IDesignTimeDbContextFactory<GLMS_AppContext>
    {
        public GLMS_AppContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<GLMS_AppContext>();

            optionsBuilder.UseSqlServer(
                "Server=.;Database=GLMS_DB;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return new GLMS_AppContext(optionsBuilder.Options);
        }
    }
}