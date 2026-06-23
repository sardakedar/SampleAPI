using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SampleAPI.DataAccess;
using System.Net;

namespace SampleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PetController(ManagementDbContext context, ILogger<BreedController> logger) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var alldata = await context.Pets.Include(b => b.breed).ToListAsync();
            return Ok(alldata);
        }

        [HttpGet("{id}", Name = nameof(GetbyId))]
        public async Task<IActionResult> GetbyId(int id)
        {
            var alldata = await context.Pets.Where(p => p.id == id).Include(b => b.breed).FirstOrDefaultAsync();
            return Ok(alldata);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePet(newpet newpet)
        {
            try
            {
                var pet = newpet.toPet();
                await context.Pets.AddAsync(pet);
                await context.SaveChangesAsync();

                return CreatedAtRoute(nameof(GetbyId), new { id = pet.id }, newpet);
            }
            catch (Exception ex)
            {
                logger?.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError);
            }
        }
    }

    public record newpet(string Name, int age, int breedId)
    {
        public Pet toPet()
        {
            return new Pet() { name = Name, age = age, BreedId = breedId };
        }
    }
}
