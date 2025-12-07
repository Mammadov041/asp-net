using aspLesson4.Entities;
using Microsoft.EntityFrameworkCore;

namespace aspLesson4.Contexts;
public class ProductDbContext :DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) {}

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
}
