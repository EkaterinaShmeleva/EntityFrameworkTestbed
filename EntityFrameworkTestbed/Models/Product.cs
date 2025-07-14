using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameworkTestbed.Models
{
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }


        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }

        // Navigation
        public required Category Category { get; set; }
    }
}
