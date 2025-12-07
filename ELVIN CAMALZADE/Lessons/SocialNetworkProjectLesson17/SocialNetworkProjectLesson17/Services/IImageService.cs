namespace SocialNetworkProjectLesson17.Services;

public interface IImageService
{
    // public methods : 
    Task<string> SaveFileAsync(IFormFile file);
}
