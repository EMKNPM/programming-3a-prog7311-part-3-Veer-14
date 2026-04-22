using GLMS_App.Data;
using Microsoft.EntityFrameworkCore;

namespace GLMS_App.Tests
{
    public static class TestHelper
    {
        public static GLMS_AppContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<GLMS_AppContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            return new GLMS_AppContext(options);
        }
    }
}