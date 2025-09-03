    
using Microsoft.AspNetCore.Mvc;
using EMS.Data;
using EMS.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace EMS.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show list of all events  
        public async Task<IActionResult> Index()
        {
            var eventsList = await _context.Set<Event>().ToListAsync();
            return View(eventsList);
        }

        // Show details of a single event  
        public  async Task<IActionResult> Details(int id)
        {
            var evnt = await _context.Events
                .Include(e => e.Registrations) // optional: show registrations  
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evnt ==  null)
                return NotFound();

            return View(evnt);
        }
    }
}
