using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_new.CustomActionFilter;
using Project_new.Data;
using Project_new.Models.Domain;
using Project_new.Models.DTO;
using Project_new.Repositories;

namespace Project_new.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository walkRepository;
        private readonly IRegionRepository regionRepository;
        private readonly IDifficultiesRepository difficultiesRepository;
        public WalksController(IMapper mapper, IWalkRepository walkRepository,IRegionRepository regionRepository,IDifficultiesRepository difficultiesRepository) {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
            this.regionRepository = regionRepository;
            this.difficultiesRepository = difficultiesRepository;
        }

        [HttpGet]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> Get([FromQuery] string? FilterOn, [FromQuery] string? FilterBy, [FromQuery] string? sortBy, [FromQuery] bool IsAscending,[FromQuery] int PageNumber, [FromQuery] int PageSize)
        {
            var check = await walkRepository.Get(FilterOn, FilterBy,sortBy,IsAscending,PageNumber,PageSize);
            return Ok(mapper.Map<List<Walk>>(check));
        }

        //[HttpGet]
        //public async Task<IActionResult> GetWalksAsync()
        //{
        //    var check = await walkRepository.GetWalksAsync();
        //    var res = mapper.Map<List<WalkDTO>>(check);
        //    return Ok(res);
        //}
        [HttpGet]
        //[Authorize(Roles ="Reader")]

        [Route("{id:Guid}")]
        public async Task<IActionResult> GetWalksByIdAsync([FromRoute] Guid id)
        {
            var res = await walkRepository.GetWalkByIdAsync(id);
            return Ok(res);
        }
        //[Authorize(Roles = "Writer")]
        [HttpPost]
        [ValidateModel] // if we use this no need to if else model state validation checker

        [HttpPost]
        [ValidateModel] // if we use this no need to if else modelstate validation checker
        public async Task<IActionResult> CreateElements([FromBody] AddWalkDTO addWalkDTO)
        {
            if (ModelState.IsValid)
            {
                var walk = mapper.Map<Walk>(addWalkDTO);
                var regions = await regionRepository.GetRegionsAsync();
                var check = regions.Find(x => x.Id == walk.RegionId);
                var difficulties = await difficultiesRepository.GetDifficultyAsync();
                var check2 = difficulties.Find(x => x.Id == walk.DifficultyId);

                if (check == null || check2 == null)
                {
                    return BadRequest("Invalid RegionId or DifficultyId");
                }

                await walkRepository.CreateElements(walk);

                return Ok(mapper.Map<AddWalkDTO>(walk));
            }
            else
            {
                return BadRequest("It shows some error bad request");
            }
        }

        //[Authorize(Roles = "Writer")]
        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateWalks([FromRoute] Guid id, [FromBody] AddWalkDTO addWalkDTO)
        {
            var check = mapper.Map<Walk>(addWalkDTO);
            var res = await walkRepository.UpdateElements(id, check);
            return Ok(res); 
        }

        //[Authorize(Roles = "Writer")]
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteElements([FromRoute] Guid id)
        {
            var check = await walkRepository.DeleteElementsAsync(id);
            return Ok(check);
        }
    }
}
