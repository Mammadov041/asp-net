namespace SocialNetworkProjectLesson17.Entities;
public class FriendRequest
{
    // public properties : 
    public int Id { get; set; }
    public string ? Content { get; set; }
    public string ? Status { get; set; }
    public string ? ReceiverId { get; set; }

    // foreign keys : 
    public string ? SenderId { get; set; }
    
    // navigation properties :
    public virtual CustomIdentityUser ? Sender { get; set; }
}
