using System.ComponentModel.DataAnnotations;

namespace SocialNetworkProjectLesson17.Models;
public class LoginViewModel
{
    // public properties : 
    [Required]
    public string ? Username { get; set; }
    [Required]
    [DataType(DataType.Password)]
    public string ? Password{ get; set; }
    public bool RememberMe {  get; set; }   
}
