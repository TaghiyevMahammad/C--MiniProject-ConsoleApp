
namespace Domain.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int Count { get; set; }
        public decimal Price { get; set; }
        public  Category Category { get; set; } = null!;   


    }
}
