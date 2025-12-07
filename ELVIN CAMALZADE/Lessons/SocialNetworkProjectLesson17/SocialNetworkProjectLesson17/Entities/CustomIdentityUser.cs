using Microsoft.AspNetCore.Identity;

namespace SocialNetworkProjectLesson17.Entities;
public class CustomIdentityUser : IdentityUser
{
    // public properties : 
    public  string ? ImageUrl { get; set; }
    public bool IsOnline { get; set; }
    public bool IsFriend { get; set; }
    public bool HasRequestPending { get; set; }
    public DateTime DisconnectTime { get; set; } = DateTime.Now;
    public string ? ConnectTime { get; set; } = string.Empty;

    // navigation properties : 
    public virtual ICollection<Friend> ? Friends { get; set; }
    public virtual ICollection<FriendRequest>?  FriendRequests { get; set; }

    // default constructor : 
    public CustomIdentityUser()
    {
        Friends = new List<Friend>();
        FriendRequests = new List<FriendRequest>();
    }
}
