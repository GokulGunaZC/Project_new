using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Project_new.Data;
using Project_new.Models.Domain;

namespace Project_new.Repositories
{
    public class SQLWalkRepository : IWalkRepository
    {
        private readonly ProjectDbContext projectDbContext;
        public SQLWalkRepository(ProjectDbContext projectDbContext)
        {
            this.projectDbContext = projectDbContext;
        }
        public async Task<Walk?> CreateElements(Walk walk)
        {
            await projectDbContext.Walks.AddAsync(walk);
            await projectDbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk?> DeleteElementsAsync(Guid id)
        {
            var check = await projectDbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if (check == null) return null;
            projectDbContext.Walks.Remove(check);
            await projectDbContext.SaveChangesAsync();
            return check;
        }

        public async Task<Walk?> GetWalkByIdAsync(Guid id)
        {
            var check = await projectDbContext.Walks.FindAsync(id);
            return check;
        }

        public async Task<List<Walk>> GetWalksAsync()
        {
            return await projectDbContext.Walks.Include("Difficulty").Include("Region").ToListAsync();
        }

        //public async Task<List<Walk>> Get(string? FilterOn = null,string? FilterBy = null)
        //{
        //    var check = projectDbContext.Walks.Include("Difficulty").Include("Region").AsQueryable();
        //    if (string.IsNullOrWhiteSpace(FilterOn) && string.IsNullOrWhiteSpace(FilterBy))
        //    {
        //        if (FilterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
        //        {
        //            check.Where(x=>x.Name.Contains(FilterBy));
        //        }
        //    }
        //    return await check.ToListAsync();

        //}
        public async Task<List<Walk>> Get(string? FilterOn, string? FilterBy,string? sortBy,bool IsAscending,int pageNumber,int pageSize)
        {
            var query = projectDbContext.Walks
                        .Include(x => x.Region)
                        .Include(x => x.Difficulty)
                        .AsQueryable();

            if (!string.IsNullOrWhiteSpace(FilterOn) && !string.IsNullOrWhiteSpace(FilterBy))
            {
                if (FilterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(x => x.Name.Contains(FilterBy));
                }
            }
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = IsAscending ? query.OrderBy(x => x.Name):query.OrderByDescending(x=>x.Name);
                }
                else if (sortBy.Equals("LengthINKMS", StringComparison.OrdinalIgnoreCase))
                {
                    query = IsAscending ? query.OrderBy(x => x.Name) : query.OrderByDescending(x => x.Name);
                }
            }
            var checkSize = (pageNumber - 1) * pageSize;

            return await query.Skip(checkSize).Take(pageSize).ToListAsync();
        }

        public async Task<Walk?> UpdateElements(Guid id, Walk walk)
        {
            var check = await projectDbContext.Walks.FindAsync(id);
            if (check == null) return null;
            check.Description = walk.Description;
            check.Name = walk.Name;
            check.LengthInKm = walk.LengthInKm;
            check.RegionId = walk.RegionId;
            check.DifficultyId = walk.DifficultyId;
            check.WalkImageUrl = walk.WalkImageUrl;
            await projectDbContext.SaveChangesAsync();
            return check;
        }
    }
}
