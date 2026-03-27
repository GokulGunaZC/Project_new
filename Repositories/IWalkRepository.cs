using Project_new.Models.Domain;
using Project_new.Models.DTO;
namespace Project_new.Repositories
{
    public interface IWalkRepository
    {
        Task<List<Walk>> GetWalksAsync();
        Task<List<Walk>> Get(string? FilterOn,string? FilterBy,string? sortBy,bool IsAscending,int pageNumber,int pageSize);
        Task<Walk?> GetWalkByIdAsync(Guid id);
        Task<Walk?> CreateElements(Walk walk);

        Task<Walk?> UpdateElements(Guid id, Walk walk);
        Task<Walk?> DeleteElementsAsync(Guid regionId);

    }
}
