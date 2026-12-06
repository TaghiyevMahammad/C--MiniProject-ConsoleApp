using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private static int _id = 0;

        public void Create(Category category)
        {
            _id++;
            category.Id = _id;
            category.CreatedDate = DateTime.Now;
            AppDbContext.Categories.Add(category);
        }

        public void Delete(Category category)
        {
            AppDbContext.Categories.Remove(category);
        }

        public Category? GetById(int id)
        {
            return AppDbContext.Categories.FirstOrDefault(c => c.Id == id);
        }

        public List<Category> GetAll()
        {
            return AppDbContext.Categories;
        }
    }
}