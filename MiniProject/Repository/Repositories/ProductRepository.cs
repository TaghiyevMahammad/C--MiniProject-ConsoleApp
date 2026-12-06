using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private static int _id = 0;

        public void Create(Product product)
        {
            _id++;
            product.Id = _id;
            product.CreatedDate = DateTime.Now;
            AppDbContext.Products.Add(product);
        }

        public void Delete(Product product)
        {
            AppDbContext.Products.Remove(product);
        }

        public Product? GetById(int id)
        {
            return AppDbContext.Products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> GetAll()
        {
            return AppDbContext.Products;
        }
    }
}