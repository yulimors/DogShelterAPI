namespace DogShelterAPI.Models
{
    public class AdoptionRequest
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ClientPhone { get; set; } = string.Empty;
        public int DogId { get; set; }
        public virtual Dog? Dog { get; set; }
        public string Status { get; set; } = "Нова";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
