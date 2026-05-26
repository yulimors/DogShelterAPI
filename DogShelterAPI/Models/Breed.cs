using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DogShelterAPI.Models
{
    public class Breed
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва породи є обов'язковою")]
        public string Name { get; set; }

        public string Description { get; set; }

        public virtual ICollection<Dog> Dogs { get; set; } = new List<Dog>();
    }
}