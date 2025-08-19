using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using munchApi.Context;
using munchApi.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace munchApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MunchController : ControllerBase
    {
        private readonly MunchContext _context;

        public MunchController(MunchContext context)
        {
            _context = context;
        }

        // POST a new record with a name
        [HttpPost]
        public async Task<IActionResult> CreateMunch(Profile profile)
        {
            if (ModelState.IsValid)
            {
                var existingProfile = await _context.Profiles.FirstOrDefaultAsync(p => p.Name == profile.Name);

                if (existingProfile != null)
                {
                    // Update the existing record
                    existingProfile.Score = profile.Score;
                    existingProfile.Time = profile.Time;
                    existingProfile.sharedCode = profile.sharedCode;
                }
                else
                {
                    // Add a new record
                    _context.Profiles.Add(profile);
                }

                await _context.SaveChangesAsync();
                return Ok(profile);
            }

            // Log validation errors to console
            var errors = ModelState.Values.SelectMany(v => v.Errors)
                                          .Select(e => e.ErrorMessage);
            Console.WriteLine(string.Join(", ", errors));

            return BadRequest(ModelState);
        }

        // GET all profiles
        [HttpGet]
        public async Task<IActionResult> GetProfiles()
        {
            var profiles = await _context.Profiles.ToListAsync();
            return Ok(profiles);
        }

                // DELETE all records
        [HttpDelete]
        public async Task<IActionResult> ClearData()
        {
            try
            {
                var profiles = await _context.Profiles.ToListAsync();
                _context.Profiles.RemoveRange(profiles);
                await _context.SaveChangesAsync();
                
                return Ok("Data cleared successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error clearing data: " + ex.Message);
                return StatusCode(500, "Failed to clear data.");
            }
        }


    }
}