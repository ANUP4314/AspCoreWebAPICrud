using AspCoreWebAPICrud.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace AspCoreWebAPICrud.Data
{
    public class APIDBContext : DbContext
    {
        public APIDBContext(DbContextOptions<APIDBContext> options) : base(options)
        {

        }
        public virtual DbSet<Student> Students { get; set; } = null;
    }
}
