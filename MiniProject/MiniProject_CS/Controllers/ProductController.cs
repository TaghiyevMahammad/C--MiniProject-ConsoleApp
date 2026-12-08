using Domain.Models;
using MiniProject.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;

namespace MiniProject.Controllers
{
    public class ProductController
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController()
        {
            _productService = new ProductService();
            _categoryService = new CategoryService();
        }

        public void Create()
        {
            if (_categoryService.GetAll().Count == 0)
            {
                Console.WriteLine(Messages.CategoryCreateFirst);
                return;
            }

            string name = ConsoleInput.ReadString(Messages.EnterProductName);
            int count = ConsoleInput.ReadCount(Messages.EnterProductCount);
            decimal price = ConsoleInput.ReadPrice(Messages.EnterProductPrice);

            ShowCategories();
            int categoryId = ConsoleInput.ReadId(Messages.EnterCategoryId);

            _productService.Create(name, count, price, categoryId);

            Console.WriteLine(Messages.ProductCreated);
        }

        public void Update()
        {
            int id = ConsoleInput.ReadId(Messages.EnterProductId);
            _productService.GetById(id);

            string name = ConsoleInput.ReadString(Messages.EnterProductName);
            int count = ConsoleInput.ReadCount(Messages.EnterProductCount);
            decimal price = ConsoleInput.ReadPrice(Messages.EnterProductPrice);

            ShowCategories();
            int categoryId = ConsoleInput.ReadId(Messages.EnterCategoryId);

            _productService.Update(id, name, count, price, categoryId);

            Console.WriteLine(Messages.ProductUpdated);
        }

        public void Delete()
        {
            int id = ConsoleInput.ReadId(Messages.EnterProductId);

            _productService.Delete(id);

            Console.WriteLine(Messages.ProductDeleted);
        }

        public void GetById()
        {
            int id = ConsoleInput.ReadId(Messages.EnterProductId);

            Product product = _productService.GetById(id);

            Console.WriteLine(product.ToInfo());
        }

        public void SearchByName()
        {
            string text = ConsoleInput.ReadString(Messages.EnterSearchText);

            ShowList(_productService.SearchByName(text), Messages.NothingFound);
        }

        public void FilterByCategoryName()
        {
            string categoryName = ConsoleInput.ReadString(Messages.EnterCategoryName);

            ShowList(_productService.FilterByCategoryName(categoryName), Messages.NothingFound);
        }

        public void SortByPrice()
        {
            ShowList(_productService.SortByPrice(), Messages.ProductListEmpty);
        }

        public void GetAll()
        {
            ShowList(_productService.GetAll(), Messages.ProductListEmpty);
        }

        private void ShowCategories()
        {
            foreach (Category category in _categoryService.GetAll())
            {
                Console.WriteLine(category.ToInfo());
            }
        }

        private void ShowList(List<Product> products, string emptyMessage)
        {
            if (products.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                return;
            }

            foreach (Product product in products)
            {
                Console.WriteLine(product.ToInfo());
            }
        }
    }
}