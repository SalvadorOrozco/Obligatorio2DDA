using Microsoft.EntityFrameworkCore;
using Obligatorio2.Data;
using Microsoft.EntityFrameworkCore.InMemory;

namespace Obligatorio2.Tests.Utils
{
    public static class InMemoryDb
    {
        public static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // BD distinta por test
                .Options;

            return new ApplicationDbContext(options);
        }
    }
}
