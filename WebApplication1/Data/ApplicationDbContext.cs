using WebApplication1.Model;
using Microsoft.EntityFrameworkCore;
namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<Tasks> Tasks { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<Tasks>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CreatedAt).IsRequired().HasDefaultValueSql("NOW()");

                entity.HasOne(e => e.User).WithMany(u => u.Tasks).HasForeignKey(e => e.UserId);
                
            
            });



            base.OnModelCreating(modelBuilder);

        }
    }
}
