using System.ComponentModel.DataAnnotations;

namespace SocialNetworkProjectLesson17.Models;
public class RegisterViewModel
{
    // public properties : 
    [Required]
    public string?  Username { get; set; }
    [Required]
    [DataType(DataType.Password)]
    public string?  Password { get; set; }
    [Required]
    [DataType(DataType.EmailAddress)]
    public string ? Email { get; set; }
    public IFormFile? File { get; set; }

    public string? ImageUrl { get; set; } = "person.png";
}
