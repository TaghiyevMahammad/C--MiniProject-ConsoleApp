using Domain.Models;

namespace Service.Helpers.Extensions
{
    public static class ModelExtensions
    {
        public static string ToInfo(this Category category)
        {
            return $"Id: {category.Id} | Ad: {category.Name} | Yaradılma tarixi: {category.CreatedDate:dd.MM.yyyy HH:mm}";
        }

        public static string ToInfo(this Product product)
        {
            return $"Id: {product.Id} | Ad: {product.Name} | Say: {product.Count} | Qiymət: {product.Price:0.00} AZN | Kateqoriya: {product.Category.Name} | Yaradılma tarixi: {product.CreatedDate:dd.MM.yyyy HH:mm}";
        }
    }
}