using Applications.API.Data;
using Applications.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Applications.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ApplicationsController(ApplicationContext context)
        {
            _context = context;
        }

        // GET: api/applications
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Application>>> GetApplications()
        {
            return await _context.Applications.ToListAsync();
        }

        // GET api/applications/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Application>> GetApplication(int id)
        {
            var application = await _context.Applications.FindAsync(id);
            if (application == null)
                return NotFound();

            return application;
        }

        // POST api/applications
        [HttpPost]
        public async Task<ActionResult<Application>> CreateApplication(Application newApplication)
        {
            _context.Applications.Add(newApplication);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetApplication), new { id = newApplication.Id }, newApplication);
        }

        // PUT api/applications/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateApplication(int id, Application updatedApplication)
        {
            if (id != updatedApplication.Id)
                return BadRequest();

            _context.Entry(updatedApplication).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ApplicationExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE api/applications/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            var application = await _context.Applications.FindAsync(id);
            if (application == null)
                return NotFound();

            _context.Applications.Remove(application);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ApplicationExists(int id)
        {
            return _context.Applications.Any(e => e.Id == id);
        }
    }
}