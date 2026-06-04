using Microsoft.EntityFrameworkCore;

namespace DogShelterAPI.Models
{
    public class ShelterDbContext : DbContext
    {
        public ShelterDbContext(DbContextOptions<ShelterDbContext> options) : base(options)
        {
        }
        public DbSet<AdoptionRequest> AdoptionRequests { get; set; } = null!;
        public DbSet<Dog> Dogs { get; set; }
        public DbSet<Breed> Breeds { get; set; }
    }
}