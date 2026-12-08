using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services.IServices;

namespace Service.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryService _categoryService;

        public ProductService()
        {
            _productRepository = new ProductRepository();
            _categoryService = new CategoryService();
        }

        public void Create(string name, int count, decimal price, int categoryId)
        {
            if (_categoryService.GetAll().Count == 0)
            {
                throw new NotFoundException(Messages.CategoryCreateFirst);
            }

            Validate(name, count, price);

            if (ExistsByName(name))
            {
                throw new AlreadyExistsException(Messages.ProductAlreadyExists);
            }

            Category category = _categoryService.GetById(categoryId);

            Product product = new Product();
            product.Name = name.Trim();
            product.Count = count;
            product.Price = price;
            product.Category = category;

            _productRepository.Create(product);
        }

        public void Update(int id, string name, int count, decimal price, int categoryId)
        {
            Product product = GetById(id);

            Validate(name, count, price);

            if (ExistsByName(name, id))
            {
                throw new AlreadyExistsException(Messages.ProductAlreadyExists);
            }

            Category category = _categoryService.GetById(categoryId);

            product.Name = name.Trim();
            product.Count = count;
            product.Price = price;
            product.Category = category;
        }

        public void Delete(int id)
        {
            Product product = GetById(id);

            _productRepository.Delete(product);
        }

        public Product GetById(int id)
        {
            Product? product = _productRepository.GetById(id);

            if (product == null)
            {
                throw new NotFoundException(Messages.ProductNotFound);
            }

            return product;
        }

        public List<Product> SearchByName(string text)
        {
            if (text.IsEmpty())
            {
                throw new EmptyNameException(Messages.EmptySearchText);
            }

            return _productRepository.GetAll().Where(p => p.Name.ContainsIgnoreCase(text)).ToList();
        }

        public List<Product> FilterByCategoryName(string categoryName)
        {
            if (categoryName.IsEmpty())
            {
                throw new EmptyNameException(Messages.EmptySearchText);
            }

            return _productRepository.GetAll().Where(p => p.Category.Name.EqualsIgnoreCase(categoryName.Trim())).ToList();
        }

        public List<Product> SortByPrice()
        {
            return _productRepository.GetAll().OrderBy(p => p.Price).ToList();
        }

        public List<Product> GetAll()
        {
            return _productRepository.GetAll();
        }

        public bool ExistsByName(string name, int excludeId = 0)
        {
            return _productRepository.GetAll().Any(p => p.Id != excludeId && p.Name.EqualsIgnoreCase(name.Trim()));
        }

        private void Validate(string name, int count, decimal price)
        {
            if (name.IsEmpty())
            {
                throw new EmptyNameException(Messages.EmptyName);
            }

            if (!name.HasLetter())
            {
                throw new InvalidNameException(Messages.NameMustHaveLetter);
            }

            if (count < 0)
            {
                throw new NegativeValueException(Messages.NegativeCount);
            }

            if (price < 0)
            {
                throw new NegativeValueException(Messages.NegativePrice);
            }

            if (price == 0)
            {
                throw new NegativeValueException(Messages.PriceMustBePositive);
            }
        }
    }
}