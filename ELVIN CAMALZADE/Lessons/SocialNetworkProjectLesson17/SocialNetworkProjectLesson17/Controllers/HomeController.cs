using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using SocialNetworkProjectLesson17.Data;
using SocialNetworkProjectLesson17.Entities;
using SocialNetworkProjectLesson17.Models;
using System.Diagnostics;

namespace SocialNetworkProjectLesson17.Controllers;
[Authorize]
public class HomeController : Controller
{
    // private readonly fields : 
    private readonly ILogger<HomeController> _logger;
    private readonly UserManager<CustomIdentityUser> _userManager;
    private readonly SocialNetworkDBContext _context;

    public HomeController(ILogger<HomeController> logger, UserManager<CustomIdentityUser> userManager, SocialNetworkDBContext context)
    {
        _logger = logger;
        _userManager = userManager;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        ViewBag.User = user;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public async Task<IActionResult> GetAllUsers()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        var myRequests = _context.FriendRequests.Where(f => f.SenderId == user.Id);
        var myFriends = _context.Friends.Where(f => f.OwnId == user.Id || f.YourFriendId == user.Id);
        var users = await _context.Users
            .Where(u => u.Id != user.Id)
            .OrderByDescending(u => u.IsOnline)
            .Select(u => new CustomIdentityUser 
            { 
                Id = u.Id,
                HasRequestPending = (myRequests.FirstOrDefault(r => r.ReceiverId == u.Id && r.Status == "Request") != null) 
                ,UserName=u.UserName,
                IsFriend = myFriends.FirstOrDefault(f => f.OwnId == user.Id || f.YourFriendId == user.Id) != null,
                IsOnline = u.IsOnline,
                ImageUrl = u.ImageUrl,
                Email=u.Email
            })
            .ToListAsync();

        foreach (var u in users)
        {
            var request = myRequests.FirstOrDefault(r => r.ReceiverId == u.Id && r.Status == "Request");
            if(request != null)
            {
                u.HasRequestPending = true;
            }
        }

        return Ok(users);
    }

    public async Task<IActionResult> SendFollow(string id)
    {
        var sender = await _userManager.GetUserAsync(HttpContext.User);
        var receiverUser = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (receiverUser != null)
        {
            _context.FriendRequests.Add(new FriendRequest
            {
                Content = $"{sender.UserName} sent friend request at {DateTime.Now.ToLongDateString()}",
                SenderId = sender.Id,
                Sender = sender,
                ReceiverId = id,
                Status = "Request"
            });
            await _context.SaveChangesAsync();
            return Ok();
        }
        return BadRequest();
    }

    public async Task<IActionResult> GetAllRequests()
    {
        var current = await _userManager.GetUserAsync(HttpContext.User);
        var requests =  _context.FriendRequests.Where(r => r.ReceiverId == current.Id);
        return Ok(requests);
    }

    public async Task<IActionResult> DeclineRequest(int id ,string senderId)
    {
        try
        {
            var current = await _userManager.GetUserAsync(HttpContext.User);
            var request = await _context.FriendRequests.FirstOrDefaultAsync(f => f.Id == id);
            _context.FriendRequests.Remove(request);
            _context.FriendRequests.Add(new FriendRequest
            {
                Content = $"{current.UserName} declined your request at {DateTime.Now.ToLongDateString()} - {DateTime.Now.ToShortTimeString()}",
                SenderId = current.Id,
                Sender = current,
                ReceiverId = senderId,
                Status = "Notification"
            });
            await _context.SaveChangesAsync();
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    public async Task<IActionResult> AcceptRequest(string userId,string senderId,int requestId)
    {
        var receiver = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
        var sender = await _userManager.Users.FirstOrDefaultAsync(u=>u.Id == senderId);

        if(receiver != null)
        {
            _context.FriendRequests.Add(new FriendRequest
            {
                Content = $"{sender.UserName} accepted friend request at {DateTime.Now.ToLongDateString()} - {DateTime.Now.ToShortTimeString()}" ,
                SenderId = sender.Id,
                Sender = sender,
                ReceiverId = receiver.Id,
                Status = "Notification"
            });

            var request = await _context.FriendRequests.FirstOrDefaultAsync(f => f.Id == requestId);
            _context.FriendRequests.Remove(request);

            _context.Friends.Add(new Friend
            {
                OwnId = sender.Id,
                YourFriendId = receiver.Id,
            });

            await _userManager.UpdateAsync(receiver);
            await _context.SaveChangesAsync();
            return Ok();
        }
        return BadRequest();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteRequest(int id)
    {
        try
        {
            var request = await _context.FriendRequests.FirstOrDefaultAsync(r => r.Id == id);
            if (request is null) return BadRequest();

            _context.FriendRequests.Remove(request);
            await _context.SaveChangesAsync();

            return Ok();
        }
        catch (Exception ex)
        { 
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete]
    public async Task<IActionResult> TakeRequest(string id)
    {
        try
        {
            var current = await _userManager.GetUserAsync(HttpContext.User);
            var request = await _context.FriendRequests.FirstOrDefaultAsync(r => r.SenderId == current.Id && current.Id == id);
            if (request is null) return BadRequest();

            _context.FriendRequests.Remove(request);
            await _context.SaveChangesAsync();

            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
