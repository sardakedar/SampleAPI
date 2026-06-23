using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SampleAPI.DataAccess;
using System.Net;
using System.Reflection.Metadata.Ecma335;

namespace SampleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BreedController(ManagementDbContext dbContext, ILogger<BreedController> logger) : ControllerBase
    {
        public async Task<IActionResult> Get()
        {
            var alldata = await dbContext.Breeds.ToListAsync();
            return alldata != null ? Ok(alldata) : NotFound();
        }

        [HttpGet("{id}", Name = nameof(GetbyId))]
        public async Task<IActionResult> GetbyId(int id)
        {
            var alldata = await dbContext.Breeds.Where(p => p.Id == id).FirstOrDefaultAsync();
            return Ok(alldata);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBreed(newBreed newbreed)
        {
            try
            {
                var breed = newbreed.tobreed();
                await dbContext.Breeds.AddAsync(breed);
                await dbContext.SaveChangesAsync();

                return CreatedAtRoute(nameof(GetbyId), new { id = breed.Id }, newbreed);
            }
            catch (Exception ex)
            {
                logger?.LogError(ex.ToString());
                return StatusCode((int)HttpStatusCode.InternalServerError);
            }    
        }
    }

    public record newBreed(string Name)
    {
        public Breed tobreed()
        {
            return new Breed(0, Name);
        }
    }
}
