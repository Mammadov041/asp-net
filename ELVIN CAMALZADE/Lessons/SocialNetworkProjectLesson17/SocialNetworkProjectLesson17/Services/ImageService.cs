namespace SocialNetworkProjectLesson17.Services;

public class ImageService : IImageService
{
    private readonly IWebHostEnvironment _environment;

    public ImageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveFileAsync(IFormFile file)
    {
        var saveImg = Path.Combine(_environment.WebRootPath,"images",file.FileName);
        using (var image = new FileStream(saveImg, FileMode.OpenOrCreate))
        {
            await file.CopyToAsync(image);
        }
        return file.FileName.ToString();
    }
}
