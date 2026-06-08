using GLMS_API.Data;
using Microsoft.EntityFrameworkCore;

namespace GLMS_App.Tests
{
    public static class TestHelper
    {
        public static GLMS_AppContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<GLMS_AppContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;

            return new GLMS_AppContext(options);
        }
    }
}