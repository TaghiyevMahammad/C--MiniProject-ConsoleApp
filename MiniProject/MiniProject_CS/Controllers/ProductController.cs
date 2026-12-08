using Domain.Models;
using MiniProject.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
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
                ConsolePrinter.Warning(Messages.CategoryCreateFirst);
                return;
            }

            string name;

            do
            {
                name = ConsoleInput.ReadText(Messages.EnterProductName, Messages.EmptyName);
            }
            while (!IsValidName(name, 0));

            int count = ConsoleInput.ReadCount(Messages.EnterProductCount);
            decimal price = ConsoleInput.ReadPrice(Messages.EnterProductPrice);
            int categoryId = ReadCategoryId();

            _productService.Create(name, count, price, categoryId);

            ConsolePrinter.Success(Messages.ProductCreated);
        }

        public void Update()
        {
            if (_productService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.ProductListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterProductId);
            Product product = _productService.GetById(id);

            ConsolePrinter.Warning(Messages.UpdateHint);

            string? name;

            while (true)
            {
                name = ConsoleInput.ReadOptionalText(Messages.EnterProductName);

                if (name == null)
                {
                    break;
                }

                if (name.Trim() == product.Name)
                {
                    ConsolePrinter.Warning(Messages.SameName);
                    continue;
                }

                if (!IsValidName(name, id))
                {
                    continue;
                }

                break;
            }

            int? count;

            while (true)
            {
                count = ConsoleInput.ReadOptionalCount(Messages.EnterProductCount);

                if (count != null && count == product.Count)
                {
                    ConsolePrinter.Warning(Messages.SameCount);
                    continue;
                }

                break;
            }

            decimal? price;

            while (true)
            {
                price = ConsoleInput.ReadOptionalPrice(Messages.EnterProductPrice);

                if (price != null && price == product.Price)
                {
                    ConsolePrinter.Warning(Messages.SamePrice);
                    continue;
                }

                break;
            }

            int? categoryId = ReadOptionalCategoryId(product.Category.Id);

            if (name == null && count == null && price == null && categoryId == null)
            {
                ConsolePrinter.Warning(Messages.NothingChanged);
                return;
            }

            _productService.Update(
                id,
                name ?? product.Name,
                count ?? product.Count,
                price ?? product.Price,
                categoryId ?? product.Category.Id);

            ConsolePrinter.Success(Messages.ProductUpdated);
        }

        public void Delete()
        {
            if (_productService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.ProductListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterProductId);
            Product product = _productService.GetById(id);

            ConsolePrinter.Info(Messages.SelectedItem);
            ConsolePrinter.Info(product.ToInfo());

            if (!ConsoleInput.ReadYesNo(Messages.DeleteProductQuestion))
            {
                ConsolePrinter.Warning(Messages.OperationCancelled);
                return;
            }

            _productService.Delete(id);

            ConsolePrinter.Success(Messages.ProductDeleted);
        }

        public void GetById()
        {
            int id = ConsoleInput.ReadId(Messages.EnterProductId);

            Product product = _productService.GetById(id);

            ConsolePrinter.Info(product.ToInfo());
        }

        public void SearchByName()
        {
            string text = ConsoleInput.ReadOptionalText(Messages.EnterSearchText) ?? "";

            if (text.IsEmpty())
            {
                ShowList(_productService.SearchByName(text), Messages.ProductListEmpty);
                return;
            }

            ShowList(_productService.SearchByName(text), Messages.NothingFound);
        }

        public void FilterByCategoryName()
        {
            string categoryName = ConsoleInput.ReadText(Messages.EnterCategoryName, Messages.EmptyName);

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

        private bool IsValidName(string name, int excludeId)
        {
            if (!name.HasLetter())
            {
                ConsolePrinter.Error(Messages.NameMustHaveLetter);
                return false;
            }

            if (_productService.ExistsByName(name, excludeId))
            {
                ConsolePrinter.Error(Messages.ProductAlreadyExists);
                return false;
            }

            return true;
        }

        private int ReadCategoryId()
        {
            ShowCategories();

            int categoryId;

            do
            {
                categoryId = ConsoleInput.ReadId(Messages.EnterCategoryId);
            }
            while (!CategoryExists(categoryId));

            return categoryId;
        }

        private int? ReadOptionalCategoryId(int currentCategoryId)
        {
            ShowCategories();

            int? categoryId;

            while (true)
            {
                categoryId = ConsoleInput.ReadOptionalId(Messages.EnterCategoryId);

                if (categoryId == null)
                {
                    break;
                }

                if (categoryId == currentCategoryId)
                {
                    ConsolePrinter.Warning(Messages.SameCategory);
                    continue;
                }

                if (!CategoryExists(categoryId.Value))
                {
                    continue;
                }

                break;
            }

            return categoryId;
        }

        private bool CategoryExists(int id)
        {
            try
            {
                _categoryService.GetById(id);
                return true;
            }
            catch (NotFoundException ex)
            {
                ConsolePrinter.Error(ex.Message);
                return false;
            }
        }

        private void ShowCategories()
        {
            foreach (Category category in _categoryService.GetAll())
            {
                ConsolePrinter.Info(category.ToInfo());
            }
        }

        private void ShowList(List<Product> products, string emptyMessage)
        {
            if (products.Count == 0)
            {
                ConsolePrinter.Warning(emptyMessage);
                return;
            }

            foreach (Product product in products)
            {
                ConsolePrinter.Info(product.ToInfo());
            }
        }
    }
}