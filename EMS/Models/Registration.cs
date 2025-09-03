using System;

namespace EMS.Models
{
    public class Registration
    {
        public int Id { get; set; }
        public string UserId { get; set; }

        // Foreign key to Event
        public int EventId { get; set; }

        public string Status { get; set; } = "Active";

        // --- CORRECT ---
        // Navigation property to access all Event details
        public Event Event { get; set; }
    }
}