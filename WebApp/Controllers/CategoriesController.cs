using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class CategoriesController: Controller
{
    private readonly AppDbContext _context;
    public CategoriesController (AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories =await _context.Categories.ToListAsync();

        return View(categories);
    }
}