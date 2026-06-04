using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DogShelterAPI.Models;

namespace DogShelterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdoptionRequestsController : ControllerBase
    {
        private readonly ShelterDbContext _context;

        public AdoptionRequestsController(ShelterDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdoptionRequest>>> GetAdoptionRequests()
        {
            return await _context.AdoptionRequests.Include(r => r.Dog).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<AdoptionRequest>> PostAdoptionRequest(AdoptionRequest request)
        {
            _context.AdoptionRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(request);
        }
    }
}