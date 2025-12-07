using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SocialNetworkProjectLesson17.Entities;

namespace SocialNetworkProjectLesson17.Data;
public class SocialNetworkDBContext : IdentityDbContext<CustomIdentityUser,CustomIdentityRole,string>
{
    // parametric constructor  : 
    public SocialNetworkDBContext(DbContextOptions<SocialNetworkDBContext> options) : base(options) { }
    
    // tables : 
    public virtual DbSet<Friend> Friends { get; set; }
    public virtual DbSet<FriendRequest> FriendRequests { get; set; }
}
