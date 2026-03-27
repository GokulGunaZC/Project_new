using AutoMapper;
using Project_new.Models.Domain;
using Project_new.Models.DTO;
namespace Project_new.Mappings
{
    public class AutoMapperClass:Profile
    {
        public AutoMapperClass()
        {
            CreateMap<Regions, RegionDTO>().ReverseMap();
            CreateMap<AddRegionDTO, Regions>().ReverseMap();
            CreateMap<UpdateRegionDTO,Regions>().ReverseMap();
            //CreateMap<AddWalkDTO, Walk>().ReverseMap();
            CreateMap<Walk,AddWalkDTO>().ReverseMap();
            CreateMap<Walk, WalkDTO>().ReverseMap(); 
            CreateMap<AddDifficultyDTO,Difficulty>().ReverseMap();

        }
    }
}
