using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace RealEstateApi.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name can't be empty")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Imagage can't be empty")]
        public string ImageUrl { get; set; }
        public ICollection<Property> Properties{ get; set; }
    }
}
