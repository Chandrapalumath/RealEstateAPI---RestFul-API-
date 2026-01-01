using System.ComponentModel.DataAnnotations;
namespace RealEstateAPI.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name cannot be empty or null")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Image URL cannot be empty or null")]
        public string ImageUrl { get; set; } = string.Empty;
        public ICollection<Property> Properties { get; set; }
    }
}
