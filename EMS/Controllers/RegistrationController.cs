using EMS.Models;
using EMS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization; // Add this for authorization

namespace EMS.Controllers
{
    
    public class RegistrationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistrationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: Registers the currently logged-in user for a specific event.
        [HttpPost]
        [ValidateAntiForgeryToken] // Protect against CSRF attacks
        public async Task<IActionResult> Register(int eventId) // Removed userId parameter
        {
            // --- FIX: Get UserId from the logged-in user's claims ---
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not authenticated.");
            }

            var evnt = await _context.Events.FindAsync(eventId);
            if (evnt == null)
            {
                return NotFound("Event not found");
            }

            // Check if the user is already registered for this event.
            var existing = await _context.Registrations
                .FirstOrDefaultAsync(r => r.EventId == eventId && r.UserId == userId);

            if (existing != null)
            {
                TempData["Message"] = "You are already registered for this event!";
                return RedirectToAction("Details", "Event", new { id = eventId });
            }

            var registration = new Registration
            {
                EventId = eventId,
                UserId = userId,
                Status = "Active",
                // --- FIX: Removed redundant data. This will be fetched via the Event navigation property. ---
                // EventTitle = evnt.Title,
                // EventLocation = evnt.Location,
                // EventDate = evnt.Date
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Registration successful!";
            return RedirectToAction("Details", "Event", new { id = eventId });
        }

        // GET: Displays a list of all events the current user is registered for.
        // --- FIX: Renamed method to fix typo ---
        [HttpGet]
        public IActionResult MyRegistrations()

        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not authenticated.");
            }
            IEnumerable<Registration> myRegisteredEvents = _context.Registrations
                .Include(r => r.Event)
                .Where(r => r.UserId == userId) 
                .ToList();


            return View(myRegisteredEvents);
        }
        // POST: Cancels an existing registration.
        [HttpPost]
        [ValidateAntiForgeryToken] // Protect against CSRF attacks
        public async Task<IActionResult> Cancel(int registrationId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var registration = await _context.Registrations
                .FirstOrDefaultAsync(r => r.Id == registrationId && r.UserId == userId);

            if (registration == null)
            {
                return NotFound("Registration not found or you do not have permission to cancel it.");
            }

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Registration cancelled successfully.";
            // --- FIX: This now correctly redirects to the renamed MyRegistrations action ---
            return RedirectToAction("MyRegistrations");
        }
    }
}