using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IProductRepository
    {
        void Create(Product product);
        void Delete(Product product);
        Product? GetById(int id);
        List<Product> GetAll();
    }
}