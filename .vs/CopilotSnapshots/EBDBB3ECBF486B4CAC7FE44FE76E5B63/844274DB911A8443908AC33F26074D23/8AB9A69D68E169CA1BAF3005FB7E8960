using Repository.Repositories.IRepositories;
using Repository.Data;
using Domain.Models;

namespace Repository.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add (Category category)
        {
            category.Id = _context.CategoryIdCounter++;
           
        }
    }
}
