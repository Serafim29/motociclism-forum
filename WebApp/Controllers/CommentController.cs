using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Models.ViewModels;
 
public class CommentController : Controller
{
    private readonly AppDbContext _context;
 
    public CommentController(AppDbContext context)
    {
        _context = context;
    }
 
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(HomeViewModel model)
    {
        bool hasError = false;
 
        if (string.IsNullOrWhiteSpace(model.Comment.Content))
        {
            ModelState.AddModelError("Comment.Content", "Comment cannot be empty.");
            hasError = true;
        }
 
        if (model.Comment.PostId.HasValue)
        {
            bool postExists = _context.Posts.Any(p => p.Id == model.Comment.PostId.Value);
 
            if (!postExists)
            {
                ModelState.AddModelError("Comment.PostId", "Post does not exist.");
                hasError = true;
            }
        }
 
        if (model.Comment.CommentId.HasValue)
        {
            bool commentExists = _context.Comments.Any(c => c.Id == model.Comment.CommentId.Value);
 
            if (!commentExists)
            {
                ModelState.AddModelError("Comment.CommentId", "Comment does not exist.");
                hasError = true;
            }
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
 
        var comment = new Comment
        {
            Content = model.Comment.Content,
            UserId = (int) userId,
            PostId = model.Comment.PostId,
            ParentCommentId = model.Comment.CommentId
        };
 
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
 
        return RedirectToAction("Index", "Home");
    }
}