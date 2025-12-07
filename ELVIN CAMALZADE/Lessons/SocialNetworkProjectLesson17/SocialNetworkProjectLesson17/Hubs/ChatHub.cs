using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SocialNetworkProjectLesson17.Data;
using SocialNetworkProjectLesson17.Entities;

namespace SocialNetworkProjectLesson17.Hubs;
public class ChatHub : Hub
{
    // private readonly fields : 
    private readonly UserManager<CustomIdentityUser> _userManager;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly SocialNetworkDBContext _context;

    // parametric constructor : 
    public ChatHub(UserManager<CustomIdentityUser> userManager, IHttpContextAccessor contextAccessor, SocialNetworkDBContext context)
    {
        _userManager = userManager;
        _contextAccessor = contextAccessor;
        _context = context;
    }

    public async override Task OnConnectedAsync()
    {
        var user = await _userManager.GetUserAsync(_contextAccessor.HttpContext.User);
        var userItem =await _context.Users.SingleOrDefaultAsync(u => u.Id == user.Id);
        userItem.IsOnline = true;
        userItem.ConnectTime = DateTime.Now.ToLongDateString() + " " + DateTime.Now.ToLongTimeString();
        await _context.SaveChangesAsync();

        string info = user.UserName + " Connected succesfully !";  
        await Clients.Others.SendAsync("Connect",info);
    }

    public async override Task OnDisconnectedAsync(Exception? exception)
    {
        var user = await _userManager.GetUserAsync(_contextAccessor.HttpContext.User);
        var userItem = await _context.Users.SingleOrDefaultAsync(u => u.Id == user.Id);
        userItem.IsOnline = false;
        userItem.DisconnectTime = DateTime.Now;
        await _context.SaveChangesAsync();

        string info = user.UserName + " Disconnected !";
        await Clients.Others.SendAsync("Disconnect", info);
    }

    public async Task SendFollow(string id)
    {
        await Clients.User(id).SendAsync("ReceiveNotification");
    }
}
