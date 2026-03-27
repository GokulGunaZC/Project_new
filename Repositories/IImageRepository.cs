using Project_new.Models.Domain;
namespace Project_new.Repositories
{
    public interface IImageRepository
    {
        Task<Image> Upload(Image image);
    }
}
