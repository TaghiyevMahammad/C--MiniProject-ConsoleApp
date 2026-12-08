using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services.IServices;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public CategoryService()
        {
            _categoryRepository = new CategoryRepository();
            _productRepository = new ProductRepository();
        }

        public void Create(string name)
        {
            if (name.IsEmpty())
            {
                throw new EmptyNameException(Messages.EmptyName);
            }

            if (!name.HasLetter())
            {
                throw new InvalidNameException(Messages.NameMustHaveLetter);
            }

            if (ExistsByName(name))
            {
                throw new AlreadyExistsException(Messages.CategoryAlreadyExists);
            }

            Category category = new Category();
            category.Name = name.Trim();

            _categoryRepository.Create(category);
        }

        public void Update(int id, string name)
        {
            Category category = GetById(id);

            if (name.IsEmpty())
            {
                throw new EmptyNameException(Messages.EmptyName);
            }

            if (!name.HasLetter())
            {
                throw new InvalidNameException(Messages.NameMustHaveLetter);
            }

            if (ExistsByName(name, id))
            {
                throw new AlreadyExistsException(Messages.CategoryAlreadyExists);
            }

            category.Name = name.Trim();
        }

        public void Delete(int id, bool deleteProducts = false)
        {
            Category category = GetById(id);

            List<Product> products = _productRepository.GetAll().Where(p => p.Category.Id == id).ToList();

            if (products.Count > 0 && !deleteProducts)
            {
                throw new CategoryHasProductsException(Messages.CategoryHasProducts);
            }

            foreach (Product product in products)
            {
                _productRepository.Delete(product);
            }

            _categoryRepository.Delete(category);
        }

        public int GetProductCount(int id)
        {
            GetById(id);

            return _productRepository.GetAll().Count(p => p.Category.Id == id);
        }

        public Category GetById(int id)
        {
            Category? category = _categoryRepository.GetById(id);

            if (category == null)
            {
                throw new NotFoundException(Messages.CategoryNotFound);
            }

            return category;
        }

        public List<Category> SortByName()
        {
            return _categoryRepository.GetAll().OrderBy(c => c.Name).ToList();
        }

        public List<Category> SearchByName(string text)
        {
            if (text.IsEmpty())
            {
                return GetAll();
            }

            return _categoryRepository.GetAll().Where(c => c.Name.ContainsIgnoreCase(text)).ToList();
        }

        public List<Category> GetAll()
        {
            return _categoryRepository.GetAll();
        }

        public bool ExistsByName(string name, int excludeId = 0)
        {
            return _categoryRepository.GetAll().Any(c => c.Id != excludeId && c.Name.EqualsIgnoreCase(name.Trim()));
        }
    }
}