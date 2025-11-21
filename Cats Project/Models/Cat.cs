using System.ComponentModel.DataAnnotations;
namespace Cats_Project.Models
{
    public class Cat
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        [Required]
        [Range(0, 40)] 
        public int Age { get; set; }

        [Required]
        public string Breed { get; set; }
        [Url]
        public string ImageUrl { get; set; }
    }
}
