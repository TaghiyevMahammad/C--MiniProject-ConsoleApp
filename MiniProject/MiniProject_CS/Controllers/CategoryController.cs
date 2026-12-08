using Domain.Models;
using MiniProject.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Extensions;
using Service.Services;
using Service.Services.IServices;

namespace MiniProject.Controllers
{
    public class CategoryController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController()
        {
            _categoryService = new CategoryService();
        }

        public void Create()
        {
            string name;

            do
            {
                name = ConsoleInput.ReadText(Messages.EnterCategoryName, Messages.EmptyName);
            }
            while (!IsValidName(name, 0));

            _categoryService.Create(name);

            ConsolePrinter.Success(Messages.CategoryCreated);
        }

        public void Update()
        {
            if (_categoryService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.CategoryListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterCategoryId);
            Category category = _categoryService.GetById(id);

            ConsolePrinter.Warning(Messages.UpdateHint);

            string? name;

            while (true)
            {
                name = ConsoleInput.ReadOptionalText(Messages.EnterCategoryName);

                if (name == null)
                {
                    break;
                }

                if (name.Trim() == category.Name)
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

            if (name == null)
            {
                ConsolePrinter.Warning(Messages.NothingChanged);
                return;
            }

            _categoryService.Update(id, name);

            ConsolePrinter.Success(Messages.CategoryUpdated);
        }

        public void Delete()
        {
            if (_categoryService.GetAll().Count == 0)
            {
                ConsolePrinter.Warning(Messages.CategoryListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterCategoryId);
            Category category = _categoryService.GetById(id);

            ConsolePrinter.Info(Messages.SelectedItem);
            ConsolePrinter.Info(category.ToInfo());

            int productCount = _categoryService.GetProductCount(id);

            if (productCount > 0)
            {
                ConsolePrinter.Warning(Messages.CategoryHasProductsWarning + productCount);

                if (!ConsoleInput.ReadYesNo(Messages.DeleteWithProductsQuestion))
                {
                    ConsolePrinter.Warning(Messages.OperationCancelled);
                    return;
                }

                _categoryService.Delete(id, true);

                ConsolePrinter.Success(Messages.CategoryDeletedWithProducts);
                return;
            }

            if (!ConsoleInput.ReadYesNo(Messages.DeleteCategoryQuestion))
            {
                ConsolePrinter.Warning(Messages.OperationCancelled);
                return;
            }

            _categoryService.Delete(id);

            ConsolePrinter.Success(Messages.CategoryDeleted);
        }

        public void GetById()
        {
            int id = ConsoleInput.ReadId(Messages.EnterCategoryId);

            Category category = _categoryService.GetById(id);

            ConsolePrinter.Info(category.ToInfo());
        }

        public void SortByName()
        {
            ShowList(_categoryService.SortByName(), Messages.CategoryListEmpty);
        }

        public void SearchByName()
        {
            string text = ConsoleInput.ReadOptionalText(Messages.EnterSearchText) ?? "";

            if (text.IsEmpty())
            {
                ShowList(_categoryService.SearchByName(text), Messages.CategoryListEmpty);
                return;
            }

            ShowList(_categoryService.SearchByName(text), Messages.NothingFound);
        }

        public void GetAll()
        {
            ShowList(_categoryService.GetAll(), Messages.CategoryListEmpty);
        }

        private bool IsValidName(string name, int excludeId)
        {
            if (!name.HasLetter())
            {
                ConsolePrinter.Error(Messages.NameMustHaveLetter);
                return false;
            }

            if (_categoryService.ExistsByName(name, excludeId))
            {
                ConsolePrinter.Error(Messages.CategoryAlreadyExists);
                return false;
            }

            return true;
        }

        private void ShowList(List<Category> categories, string emptyMessage)
        {
            if (categories.Count == 0)
            {
                ConsolePrinter.Warning(emptyMessage);
                return;
            }

            foreach (Category category in categories)
            {
                ConsolePrinter.Info(category.ToInfo());
            }
        }
    }
}