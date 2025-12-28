using exam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace exam.Data
{
    public class ApplicationDbContext : DbContext
    {
        private const string DEFAULT_CONNECTION_STRING_NAME = "Default";
        public DbSet<TaskEntity> Tasks { get; set; }
        private readonly IConfiguration _configuration;
        public ApplicationDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {    
            base.OnConfiguring(optionsBuilder);
            if (optionsBuilder.IsConfigured)
                return;
            string? connectionString = _configuration.GetConnectionString(DEFAULT_CONNECTION_STRING_NAME);
            if (string.IsNullOrEmpty(connectionString))
                throw new MissingFieldException("Ошибка connectionString = NULL в ApplicationDbContext.cs");
            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
