using aspLesson4.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace aspLesson4.Pages.Product
{
    public class IndexModel : PageModel
    {
        public List<Entities.Product> Products { get; set; }
        private readonly ProductDbContext _context;
        public string Info { get; set; }

        [BindProperty]
        public Entities.Product Product { get; set; }
        public IndexModel(ProductDbContext context)
        {
            _context = context;
        }
        public void OnGet(string info)
        {
            Products = _context.Products.ToList();
            Info = info;
        }

        public IActionResult OnPost()
        {
            if(Product is not null)
            {
                _context.Products.Add(Product);
                _context.SaveChanges();
                Info = $"{Product.Name} added succesfulyy !";
                return RedirectToPage("Index",new {info = Info});
            }
            return RedirectToPage("Index", new { info = "Data is null !" });
        }
    }
}
