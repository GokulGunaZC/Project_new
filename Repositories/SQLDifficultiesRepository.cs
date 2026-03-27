using Microsoft.EntityFrameworkCore;
using Project_new.Data;
using Project_new.Models.Domain;

namespace Project_new.Repositories
{
    public class SQLDifficultiesRepository : IDifficultiesRepository
    {
        private readonly ProjectDbContext _context;
        public SQLDifficultiesRepository(ProjectDbContext projectDbContext)
        {
            this._context = projectDbContext;
        }

        public async Task<List<Difficulty>> GetDifficultyAsync()
        {
            return await _context.Difficulties.ToListAsync();
        }
    }
}
