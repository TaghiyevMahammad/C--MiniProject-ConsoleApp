using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface ICategoryRepository
    {
        void Create(Category category);
        void Delete(Category category);
        Category? GetById(int id);
        List<Category> GetAll();
    }
}