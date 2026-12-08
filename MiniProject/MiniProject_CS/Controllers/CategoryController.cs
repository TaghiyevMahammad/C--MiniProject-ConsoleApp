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
            string name = ReadUniqueName(0);

            _categoryService.Create(name);

            Console.WriteLine(Messages.CategoryCreated);
        }

        public void Update()
        {
            int id = ConsoleInput.ReadId(Messages.EnterCategoryId);
            _categoryService.GetById(id);

            string name = ReadUniqueName(id);

            _categoryService.Update(id, name);

            Console.WriteLine(Messages.CategoryUpdated);
        }

        public void Delete()
        {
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
            string text = ConsoleInput.ReadText(Messages.EnterSearchText, Messages.EmptySearchText);

            ShowList(_categoryService.SearchByName(text), Messages.NothingFound);
        }

        public void GetAll()
        {
            ShowList(_categoryService.GetAll(), Messages.CategoryListEmpty);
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
        private string ReadUniqueName(int excludeId)
        {
            while (true)
            {
                string name = ConsoleInput.ReadText(Messages.EnterCategoryName, Messages.EmptyName);

                if (!name.HasLetter())
                {
                    Console.WriteLine(Messages.NameMustHaveLetter);
                    continue;
                }

                if (_categoryService.ExistsByName(name, excludeId))
                {
                    Console.WriteLine(Messages.CategoryAlreadyExists);
                    continue;
                }

                return name;
            }
        }
    }
}