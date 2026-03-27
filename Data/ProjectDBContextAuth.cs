using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Project_new.Data
{
    public class ProjectDBContextAuth:IdentityDbContext
    {
        public ProjectDBContextAuth(DbContextOptions<ProjectDBContextAuth> options):base(options) 
        {
            
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var WriterMode = "5e207a2d-7f22-4ca8-9fb3-8b3c4d989ab1";
            var ReaderMode = "bc355c19-e2f8-46bc-b9e6-5be076851496";
            var model = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id=ReaderMode,
                    ConcurrencyStamp = ReaderMode,
                    Name="Reader",
                    NormalizedName = "Reader".ToUpper()
                },
                new IdentityRole
                {
                    Id = WriterMode,
                    ConcurrencyStamp= WriterMode,
                    Name="Writer",
                    NormalizedName = "Writer".ToUpper(),
                }
            };
            builder.Entity<IdentityRole>().HasData(model);
        }

    }
}
