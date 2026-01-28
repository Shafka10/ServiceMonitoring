using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceMonitoringAPI.Data;
using ServiceMonitoringAPI.Models;
using System;

namespace ServiceMonitoringAPI.Controllers
{
    [Route("api/service")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private static readonly HttpClient HttpClient = new();

        private readonly AppDbContext _context;

        public ServiceController(AppDbContext context)
        {
            _context = context;
        }

        // Hämta alla tjänster och deras status
        [HttpGet("/services")]
        public async Task<ActionResult<IEnumerable<Service>>> GetServices()
        {
            var services = await _context.Services.ToListAsync();

            foreach (var service in services)
            {
                service.Status = await IsServiceAvailable(service.Url);
            }

            return Ok(services);
        }

        // Lägg till en ny tjänst
        [HttpPost("/service")]
        public async Task<ActionResult<Service>> AddService(Service service)
        {
            _context.Services.Add(service);
            await _context.SaveChangesAsync();


            return CreatedAtAction(nameof(GetServices), new { id = service.Id }, service);
        }

        // Ta bort en tjänst
        [HttpDelete("/service/{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var serviceToDelete = await _context.Services.FindAsync(id);

            if (serviceToDelete == null)
            {
                return NotFound(new { message = $"Service with ID {id} not found." });
            }

            _context.Services.Remove(serviceToDelete);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occured with the database" });
            }

            return NoContent();
        }

        // Kolla om en tjänst är online
        private static async Task<bool> IsServiceAvailable(string url)
        {
            try
            {
                using var response = await HttpClient.GetAsync(url);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred" + ex.Message);
                return false;
            }
        }
    }
}
