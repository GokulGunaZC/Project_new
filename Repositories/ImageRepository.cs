using Project_new.Data;
using Project_new.Models.Domain;

namespace Project_new.Repositories
{
    public class ImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly ProjectDbContext projectDbContext;

        public ImageRepository(IWebHostEnvironment webHostEnvironment,IHttpContextAccessor httpContextAccessor,ProjectDbContext projectDbContext) {
            this.webHostEnvironment = webHostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
            this.projectDbContext = projectDbContext;
        }
            //var localpathfile = Path.Combine(webHostEnvironment.ContentRootPath, "Images", image.FileName, image.FileExtension);
            //using var stream = new FileStream(localpathfile, FileMode.Create);
            //// https://localhost:7147/Images/image.jpg{based upon the file extension}
            //var urlchecker = $"{httpContextAccessor.HttpContext.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}://{httpContextAccessor.HttpContext.Request.PathBase}/Images/{image.FileName}/{image.FileExtension}";
            //image.FilePath = urlchecker;
            //await projectDbContext.AddAsync(image);
            //await projectDbContext.SaveChangesAsync();
            //return image;
            public async Task<Image> Upload(Image image)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Images");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var extension = Path.GetExtension(image.File.FileName);
            var safeFileName = string.IsNullOrWhiteSpace(image.FileName)
                ? Path.GetFileNameWithoutExtension(image.File.FileName)
                : image.FileName;

            var fullFileName = safeFileName + extension;
            var fullPath = Path.Combine(folderPath, fullFileName);

            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                await image.File.CopyToAsync(fileStream);
            }

            var request = httpContextAccessor.HttpContext?.Request;

            var fileUrl = request == null
                ? $"/Images/{fullFileName}"
                : $"{request.Scheme}://{request.Host}{request.PathBase}/Images/{fullFileName}";

            image.FileName = safeFileName;
            image.FileExtension = extension;
            image.FileSizeInBytes = image.File.Length;
            image.FilePath = fileUrl;

            await projectDbContext.Images.AddAsync(image);
            await projectDbContext.SaveChangesAsync();

            return image;
        }
    }
}
