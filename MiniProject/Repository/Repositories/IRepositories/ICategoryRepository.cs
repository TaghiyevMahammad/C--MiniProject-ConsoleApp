using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface ICategoryRepository
    {
        void Add(Category category);
        Category GetById(int id);
        List<Category> GetAll();
        void Delete(Category category);

    }
}
