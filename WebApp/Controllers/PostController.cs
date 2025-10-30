using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Models.ViewModels;
 
public class PostController : Controller
{
    private readonly AppDbContext _context;
 
    public PostController(AppDbContext context)
    {
        _context = context;
    }
 
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(HomeViewModel model)
    {
        bool hasError = false;
 
        if (string.IsNullOrWhiteSpace(model.Post.Title))
        {
            ModelState.AddModelError("Post.Title", "Title cannot be empty.");
            hasError = true;
        }
 
        if (string.IsNullOrWhiteSpace(model.Post.Content))
        {
            ModelState.AddModelError("Post.Content", "Content cannot be empty.");
            hasError = true;
        }
 
        bool categoryExists = _context.Categories.Any(c => c.Id == model.Post.CategoryId);
 
        if (!categoryExists)
        {
            ModelState.AddModelError("Post.CategoryId", "Category does not exist.");
            hasError = true;
        }
 
        if (hasError)
        {
            return View("Index", model);
        }
 
        int? userId = HttpContext.Session.GetInt32("UserId");
 
        if (userId == null)
        {
            return RedirectToAction("Login", "Auth");
        }
 
        var post = new Post
        {
            Title = model.Post.Title,
            Content = model.Post.Content,
            CategoryId = model.Post.CategoryId,
            UserId = (int) userId
        };
 
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();
 
        return RedirectToAction("Index", "Home");
    }
}