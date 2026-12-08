using System.Text;
using MiniProject.Controllers;
using MiniProject.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;

namespace MiniProject
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            CategoryController categoryController = new CategoryController();
            ProductController productController = new ProductController();

            while (true)
            {
                Console.WriteLine();
    ConsolePrinter.Menu(Messages.Menu);
                Console.Write(Messages.ChooseOption);

                string input = (Console.ReadLine() ?? "").Trim();

                if (input.StartsWith("+") || !int.TryParse(input, out int choice))
                {
                    ConsolePrinter.Error(Messages.WrongChoice);
                    ConsolePrinter.Pause(Messages.PressAnyKey);
                    continue;
                }

                if ((MenuOption)choice == MenuOption.Exit)
                {
                    ConsolePrinter.Success(Messages.Goodbye);
                    return;
                }

                Console.WriteLine();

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
                        default:
                            ConsolePrinter.Error(Messages.WrongChoice);
                            break;
                    }
                }
                catch (NotFoundException ex)
                {
                    ConsolePrinter.Error(ex.Message);
                }
                catch (EmptyNameException ex)
                {
                    ConsolePrinter.Error(ex.Message);
                }
                catch (NegativeValueException ex)
                {
                    ConsolePrinter.Error(ex.Message);
                }
                catch (CategoryHasProductsException ex)
                {
                    ConsolePrinter.Error(ex.Message);
                }
                catch (AlreadyExistsException ex)
                {
                    ConsolePrinter.Error(ex.Message);
                }
                catch (InvalidNameException ex)
                {
                    ConsolePrinter.Error(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsolePrinter.Error(Messages.UnexpectedError + ex.Message);
                }

                ConsolePrinter.Pause(Messages.PressAnyKey);
            }
        }
    }
}