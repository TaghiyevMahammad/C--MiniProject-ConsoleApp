using Domain.Models;

namespace Repository.Data
{
    public static class AppDbContext
    {
        public static List<Category> Categories = new List<Category>();
        public static List<Product> Products = new List<Product>();
    }
}