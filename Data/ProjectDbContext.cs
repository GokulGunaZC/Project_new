using Microsoft.EntityFrameworkCore;
using Project_new.Models.Domain;
namespace Project_new.Data
{
    public class ProjectDbContext(DbContextOptions<ProjectDbContext> options) : DbContext(options)
    {

        //protected ProjectDbContext()
        //{
        //}
        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Regions> Regions  { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var difficulty = new List<Difficulty>()
            {
                new()
                {
                    Id=Guid.Parse("8d0045fe-01bb-4e22-9c42-0b568533a519"),
                    Name = "Easy"
                },
                new()
                {
                    Id = Guid.Parse("345c63f2-3e78-41d6-82d6-9df6520c7274"),
                    Name = "Medium"
                },
                new()
                {
                    Id = Guid.Parse("72578314-944e-45bf-ae0a-554d96f65149"),
                    Name = "Hard"
                }
            };
            var regions = new List<Regions>()
            {
                new()
                {
                    Id = Guid.Parse("9d5c62f3-17c1-4c91-b838-4e33ddaf72d7"),
                    Name = "Auckerland",
                    Code = "AUC",
                    //RegionImageUrl = null
                },
                new()
                {
                    Id = Guid.Parse("7636aa0c-d1c7-4c22-8f9f-1b0d02df5059"),
                    Name = "Disney",
                    Code = "DIS"
                }
            };
            modelBuilder.Entity<Regions>().HasData(regions);
            modelBuilder.Entity<Difficulty>().HasData(difficulty);

        }
    }
}
