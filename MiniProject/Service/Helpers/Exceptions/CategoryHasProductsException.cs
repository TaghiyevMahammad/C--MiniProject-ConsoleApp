namespace Service.Helpers.Exceptions
{
    public class CategoryHasProductsException : Exception
    {
        public CategoryHasProductsException(string message) : base(message)
        {
        }
    }
}