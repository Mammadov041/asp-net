using aspLesson4.Contexts;
using aspLesson4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;

namespace aspLesson4.ViewComponents;
public class CategoryListViewComponent : ViewComponent
{
    private readonly ProductDbContext _context;

    public CategoryListViewComponent(ProductDbContext context)
    {
        _context = context;
    }

    public ViewViewComponentResult Invoke()
    {
        var categories = _context.Categories.Select(c => new CategoryViewModel { Title = c.Title });
        return View(new CategoryListViewModel
        {
            Categories = categories
        });
    }
}
