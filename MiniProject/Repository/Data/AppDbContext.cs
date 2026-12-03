using Domain.Models;
namespace Repository.Data
{
    public class AppDbContext
    {
        public List<Category> Categories = new List<Category>();
        public List<Product> Products = new List<Product>();
        public int CategoryIdCounter { get; set; } = 1;
        public int ProductIdCounter { get; set; } = 1;


    }
}
