using Microsoft.EntityFrameworkCore;
using Project_new.Data;
using Project_new.Models.Domain;
using Project_new.Models.DTO;

namespace Project_new.Repositories
{
    public class SqlRepository:IRegionRepository
    {
        private readonly ProjectDbContext _projectDbContext;
        public SqlRepository(ProjectDbContext projectDbContext)
        {
            this._projectDbContext = projectDbContext; 
        }

        public async Task<List<Regions>> GetRegionsAsync()
        {
            return await _projectDbContext.Regions.ToListAsync();
        }
        public async Task<Regions?> GetRegionsByIdAsync(Guid id)
        {
            return await _projectDbContext.Regions.FirstOrDefaultAsync(x=> x.Id == id);
        }
        public async Task<Regions?> CreateElements(Regions regions)
        {
            await _projectDbContext.Regions.AddAsync(regions);
            await _projectDbContext.SaveChangesAsync();
            return regions;
        }
        public async Task<Regions?> UpdateElements(Guid id,Regions regions)
        {
            var checker = await _projectDbContext.Regions.FirstOrDefaultAsync(x=>x.Id == id);
            if (checker == null)
            {
                return null;
            }
            checker.Name = regions.Name;
            checker.Code = regions.Code;
            checker.RegionImageUrl = regions.RegionImageUrl;
            await _projectDbContext.SaveChangesAsync();
            return regions;
        }
        public async Task<Regions?> DeleteElementsAsync(Guid id)
        {
            var check = await _projectDbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if (check == null) return null;
            _projectDbContext.Regions.Remove(check);
            await _projectDbContext.SaveChangesAsync();
            return check;
        }
    }
}
