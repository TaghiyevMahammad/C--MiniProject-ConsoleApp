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

            Console.WriteLine(Messages.CategoryCreated);
        }

        public void Update()
        {
            if (_categoryService.GetAll().Count == 0)
            {
                Console.WriteLine(Messages.CategoryListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterCategoryId);
            Category category = _categoryService.GetById(id);

            Console.WriteLine(Messages.UpdateHint);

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
                    Console.WriteLine(Messages.SameName);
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
                Console.WriteLine(Messages.NothingChanged);
                return;
            }

            _categoryService.Update(id, name);

            Console.WriteLine(Messages.CategoryUpdated);
        }

        public void Delete()
        {
            if (_categoryService.GetAll().Count == 0)
            {
                Console.WriteLine(Messages.CategoryListEmpty);
                return;
            }

            GetAll();

            int id = ConsoleInput.ReadId(Messages.EnterCategoryId);

            _categoryService.Delete(id);

            Console.WriteLine(Messages.CategoryDeleted);
        }

        public void GetById()
        {
            int id = ConsoleInput.ReadId(Messages.EnterCategoryId);

            Category category = _categoryService.GetById(id);

            Console.WriteLine(category.ToInfo());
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
                Console.WriteLine(Messages.NameMustHaveLetter);
                return false;
            }

            if (_categoryService.ExistsByName(name, excludeId))
            {
                Console.WriteLine(Messages.CategoryAlreadyExists);
                return false;
            }

            return true;
        }

        private void ShowList(List<Category> categories, string emptyMessage)
        {
            if (categories.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                return;
            }

            foreach (Category category in categories)
            {
                Console.WriteLine(category.ToInfo());
            }
        }
    }
}