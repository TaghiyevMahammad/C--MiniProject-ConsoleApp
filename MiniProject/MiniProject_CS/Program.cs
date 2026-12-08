using System.Text;
using MiniProject.Controllers;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;

namespace MiniProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            CategoryController categoryController = new CategoryController();
            ProductController productController = new ProductController();

            while (true)
            {
                Console.WriteLine(Messages.Menu);
                Console.Write(Messages.ChooseOption);

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine(Messages.WrongChoice);
                    continue;
                }

                try
                {
                    switch ((MenuOption)choice)
                    {
                        case MenuOption.CreateCategory:
                            categoryController.Create();
                            break;
                        case MenuOption.UpdateCategory:
                            categoryController.Update();
                            break;
                        case MenuOption.DeleteCategoryById:
                            categoryController.Delete();
                            break;
                        case MenuOption.GetCategoryById:
                            categoryController.GetById();
                            break;
                        case MenuOption.SortCategoriesByName:
                            categoryController.SortByName();
                            break;
                        case MenuOption.SearchCategoriesByName:
                            categoryController.SearchByName();
                            break;
                        case MenuOption.GetAllCategories:
                            categoryController.GetAll();
                            break;
                        case MenuOption.CreateProduct:
                            productController.Create();
                            break;
                        case MenuOption.UpdateProduct:
                            productController.Update();
                            break;
                        case MenuOption.DeleteProductById:
                            productController.Delete();
                            break;
                        case MenuOption.GetProductById:
                            productController.GetById();
                            break;
                        case MenuOption.SearchProductsByName:
                            productController.SearchByName();
                            break;
                        case MenuOption.FilterProductsByCategoryName:
                            productController.FilterByCategoryName();
                            break;
                        case MenuOption.SortProductsByPrice:
                            productController.SortByPrice();
                            break;
                        case MenuOption.GetAllProducts:
                            productController.GetAll();
                            break;
                        case MenuOption.Exit:
                            Console.WriteLine(Messages.Goodbye);
                            return;
                        default:
                            Console.WriteLine(Messages.WrongChoice);
                            break;
                    }
                }
                catch (NotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (EmptyNameException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (NegativeValueException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (CategoryHasProductsException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (AlreadyExistsException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (InvalidNameException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(Messages.UnexpectedError + ex.Message);
                }

            }
        }
    }
}