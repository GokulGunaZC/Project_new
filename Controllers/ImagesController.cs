using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_new.Models.DTO;
using Project_new.Repositories;
using Project_new.Models.Domain;

namespace Project_new.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }
        [HttpPost("Upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] ImagesDTO imagesDTO)
        {
            ValidationState(imagesDTO);
            if (imagesDTO.File == null || imagesDTO.File.Length == 0)
            {
                return BadRequest("Please upload a valid image file.");
            }

            var imageDomain = new Image
            {
                File = imagesDTO.File,
                FileExtension = Path.GetExtension(imagesDTO.File.FileName),
                FileName = imagesDTO.FileName,
                FileDescription = imagesDTO.FileDescription,
                FileSizeInBytes = imagesDTO.File.Length,
            };

            await imageRepository.Upload(imageDomain);

            return Ok(imageDomain);
        }
        private void ValidationState(ImagesDTO images)
        {
            var check = new string[] {".jpg",".jpeg",".png" };
            if (!check.Contains(Path.GetExtension(images.File.Name)))
            {
                ModelState.AddModelError("file","unsupported file format");
            }
            if(images.File.Length > 1000000000000)
            {
                ModelState.AddModelError("file", "File size is more reduce it");
            }


        }
    }
}
