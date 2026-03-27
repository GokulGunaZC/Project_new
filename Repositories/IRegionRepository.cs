using Project_new.Models.Domain;
using Project_new.Models.DTO;

namespace Project_new.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Regions>> GetRegionsAsync();
        Task<Regions?> GetRegionsByIdAsync(Guid regionId);

        Task<Regions?> CreateElements(Regions regions);

        Task<Regions?> UpdateElements(Guid id,Regions regions);
        Task<Regions?> DeleteElementsAsync(Guid regionId);
    }
}
