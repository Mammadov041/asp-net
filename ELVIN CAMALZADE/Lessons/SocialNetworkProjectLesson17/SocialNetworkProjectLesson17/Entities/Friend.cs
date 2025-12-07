namespace SocialNetworkProjectLesson17.Entities;
public class Friend
{
    // public properties : 
    public int Id { get; set; }
    public string ? OwnId { get; set; }

    // foreign keys : 
    public string ? YourFriendId { get; set; }

    // navigation properties :
    public virtual CustomIdentityUser ? YourFriend { get; set; }
}
