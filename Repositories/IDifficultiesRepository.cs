using Project_new.Models.Domain;

namespace Project_new.Repositories
{
    public interface IDifficultiesRepository
    {
        Task<List<Difficulty>> GetDifficultyAsync();
    }
}
