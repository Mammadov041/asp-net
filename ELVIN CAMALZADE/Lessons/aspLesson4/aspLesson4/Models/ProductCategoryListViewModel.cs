using aspLesson4.Entities;

namespace aspLesson4.Models;
public class ProductCategoryListViewModel
{
    public IQueryable<ProductViewModel> ? Products { get; set; }
    public IQueryable<CategoryViewModel> ? Categories { get; set; }
}
