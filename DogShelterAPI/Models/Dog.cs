using System.ComponentModel.DataAnnotations;

namespace DogShelterAPI.Models
{
    public class Dog
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Кличка собаки є обов'язковою")]
        public string Name { get; set; }

        public int Age { get; set; }

        public string Status { get; set; }

        public string Description { get; set; }

        public int BreedId { get; set; }

        public virtual Breed? Breed { get; set; }
    }
}