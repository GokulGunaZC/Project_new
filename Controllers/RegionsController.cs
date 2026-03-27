using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_new.Data;
using Project_new.Mappings;
using Project_new.Models.Domain;
using Project_new.Models.DTO;
using Project_new.Repositories;
using System.Linq;
namespace Project_new.Controllers
{ 

    [Route("api/[controller]")]
    [ApiController]
    //[AllowAnonymous]
    public class RegionsController : ControllerBase
    {
        // dependency injection...
        private readonly ProjectDbContext projectDbContext;
        private readonly IRegionRepository repositoryContext;
        private readonly IMapper mapper;
        public RegionsController(ProjectDbContext projectDbContext,IRegionRepository RepositoryContext,IMapper mapper)
        {
            this.projectDbContext = projectDbContext;
            this.repositoryContext = RepositoryContext;   
            this.mapper = mapper;
        }
        //[HttpGet]
        //public IActionResult GetAll()
        //{
        //    var result = projectDbContext.Regions.ToList();
        //    return Ok(result);
        //}


        //[HttpGet]
        //[Route("{id:Guid}")]
        //public IActionResult GetById([FromRoute]Guid id)
        //{
        //    var result = projectDbContext.Regions.Find(id);
        //    if(result == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(result);
        //
        //[Authorize(Roles ="Reader")]
        //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Reader")]
        //}
        [HttpGet("debug")]
        public IActionResult Debug()
        {
            return Ok(User.Claims.Select(c => new { c.Type, c.Value }));
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await repositoryContext.GetRegionsAsync();
            //var result = await projectDbContext.Regions.ToListAsync();
            //var region = new List<RegionDTO>();
            //foreach (var regionDTO in result)
            //{
            //    region.Add(new RegionDTO()
            //    {
            //        Id = regionDTO.Id,
            //        Name = regionDTO.Name,
            //        Code = regionDTO.Code,
            //        RegionImageUrl = regionDTO.RegionImageUrl,
            //    });
            //}
            var region = mapper.Map<List<RegionDTO>>(result);
            return Ok(region);
        }
        //[Authorize(Roles ="Reader")]
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //var result = projectDbContext.Regions.Find(id);
            //var regionDTO = await projectDbContext.Regions.FindAsync(id);
            var regionDTO = await repositoryContext.GetRegionsByIdAsync(id);
            //var region = new List<RegionDTO>();
            if (regionDTO == null)
            {
                return NotFound();
            }
            //else
            //{
            //    //region.Add(new RegionDTO()
            //    //{
            //    //    Id = regionDTO.Id,
            //    //    Name = regionDTO.Name,
            //    //    Code = regionDTO.Code,
            //    //    RegionImageUrl = regionDTO.RegionImageUrl,
            //    //});
            //}

            //using automapper
            var region = mapper.Map<RegionDTO>(regionDTO);
            return Ok(region);
        }

        //[Authorize(Roles = "Writer")]
        [HttpPost]
        public async Task<IActionResult> CreateElements([FromBody] AddRegionDTO addRegionDTO)
        {
            // DTO -> Domain
            //var regionDTO = new Regions()
            //{
            //    Code = addRegionDTO.Code,
            //    Name = addRegionDTO.Name,
            //    RegionImageUrl = addRegionDTO.RegionImageUrl,
            //};
            var regionDTO = mapper.Map<Regions>(addRegionDTO);


            //await projectDbContext.Regions.AddAsync(regionDTO);
            //await projectDbContext.SaveChangesAsync();

            await repositoryContext.CreateElements(regionDTO);
            //Domain -> DTO
            //var region = new RegionDTO()
            //{
            //    Code = regionDTO.Code,
            //    Name = regionDTO.Name,
            //    RegionImageUrl = regionDTO.RegionImageUrl,
            //};
            var region = mapper.Map<AddRegionDTO>(regionDTO);
            return CreatedAtAction(nameof(CreateElements), new { Id = regionDTO.Id }, regionDTO);
        }

        //[Authorize(Roles = "Writer")]

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateElements([FromRoute] Guid id, [FromBody] UpdateRegionDTO updateRegionDTO)
        {
            //var regionsDTO = projectDbContext.Regions.Find(id);
            //var regionsDTO = await projectDbContext.Regions.FirstOrDefaultAsync(region => region.Id == id);
            //if (regionsDTO == null) return NotFound();
            //regionsDTO.Name = updateRegionDTO.Name;
            //regionsDTO.Code = updateRegionDTO.Code;
            //regionsDTO.RegionImageUrl = updateRegionDTO.RegionImageUrl;
            //await projectDbContext.SaveChangesAsync();

            //DTO -> DOMAIN
            //var regioncheck = new Regions()
            //{
            //    Name = updateRegionDTO.Name,
            //    Code = updateRegionDTO.Code,
            //    RegionImageUrl = updateRegionDTO.RegionImageUrl,
            //};
            var regioncheck = mapper.Map<Regions>(updateRegionDTO);
            var regionsDTO = await repositoryContext.UpdateElements(id,regioncheck);

            // DOMAIN -> DTO
            //var region = new RegionDTO()
            //{
            //    Code = regionsDTO.Code,
            //    Name = regionsDTO.Name,
            //    RegionImageUrl = regionsDTO.RegionImageUrl,
            //};
            var region = mapper.Map<UpdateRegionDTO>(regioncheck);
            return Ok(region);
        }

        //[Authorize(Roles = "Writer")]
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteElements([FromRoute] Guid id)
        {
            //var regionsDTO = await projectDbContext.Regions.FirstOrDefaultAsync(x=>x.Id == id);
            //if (regionsDTO == null) return NotFound();
            //projectDbContext.Regions.Remove(regionsDTO);
            //await projectDbContext.SaveChangesAsync();
            var regionsDTO = await repositoryContext.DeleteElementsAsync(id);
            return Ok(regionsDTO);
        }

    }
}
